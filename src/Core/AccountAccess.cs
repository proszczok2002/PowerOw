using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace PowerOw;

internal sealed class UpdateConsentUnavailableException()
    : InvalidOperationException("An unelevated desktop token is unavailable.");

internal static class AccountAccess
{
    private const int TokenSessionId = 12;
    private const int TokenElevationType = 18;
    private const int TokenLinkedToken = 19;
    private const int TokenElevation = 20;
    private const int TokenElevationTypeDefault = 1;
    private static readonly Guid LocalData = new("F1B32785-6FBA-4FCF-9D55-7B8E7F157091");
    private static readonly Guid Startup = new("B97D20BB-F46A-4C97-BA10-5E3608430854");
    private static SafeAccessTokenHandle? shellToken;
    [ThreadStatic] private static bool impersonating;
    internal static string? Sid { get; private set; }
    internal static bool Available { get; private set; }

    internal static void Initialize()
    {
        // The main window is elevated. Registry and file operations belonging to the desktop account
        // use Explorer's token so that redirected folders and registry links cannot gain write access.
        shellToken = OpenDesktopToken();
        using var identity = WindowsIdentity.GetCurrent();
        if (shellToken is null && GetTokenInformation(identity.AccessToken, TokenLinkedToken, out IntPtr linked, IntPtr.Size, out _))
        {
            var candidate = new SafeAccessTokenHandle(linked);
            using var account = new WindowsIdentity(candidate.DangerousGetHandle());
            if (!new WindowsPrincipal(account).IsInRole(WindowsBuiltInRole.Administrator))
                shellToken = candidate;
            else
                candidate.Dispose();
        }
        if (shellToken is not null)
        {
            using var desktopIdentity = new WindowsIdentity(shellToken.DangerousGetHandle());
            Sid = desktopIdentity.User?.Value;
            Available = Sid is not null;
        }
    }

    internal static void Dispose()
    {
        shellToken?.Dispose();
        shellToken = null;
    }

    internal static T Run<T>(Func<T> action)
    {
        if (shellToken is null || impersonating)
            return action();
        return WindowsIdentity.RunImpersonated(shellToken, () =>
        {
            impersonating = true;
            try { return action(); }
            finally { impersonating = false; }
        });
    }

    internal static string Folder(Environment.SpecialFolder folder)
    {
        if (shellToken is null || folder is not (Environment.SpecialFolder.LocalApplicationData or Environment.SpecialFolder.Startup))
            return Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify);
        Guid id = folder == Environment.SpecialFolder.Startup ? Startup : LocalData;
        int result = SHGetKnownFolderPath(ref id, 0x4000, shellToken, out var name);
        try
        {
            return result >= 0 ? Marshal.PtrToStringUni(name) ?? "" : throw new StartupException(Problem.BadTarget);
        }
        finally { Marshal.FreeCoTaskMem(name); }
    }

    internal static RegistryKey OpenUser(RegistryView view)
    {
        if (!impersonating)
            return RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, view);
        int result = RegOpenCurrentUser(0x02000000 | (view == RegistryView.Registry32 ? 0x200 : 0x100), out var handle);
        if (result != 0)
            throw new System.ComponentModel.Win32Exception(result);
        return RegistryKey.FromHandle(handle, view);
    }

    internal static Task<int> StartUpdateConsent(Func<SecurityIdentifier?, string> prepareLauncher, string language, bool tray)
    {
        var desktop = shellToken;
        using var current = OpenDesktopToken();
        if (current is not null)
        {
            if (desktop is not null && !SameDesktopAccount(desktop, current))
                throw new UpdateConsentUnavailableException();
            if (IsUnelevated(current))
                desktop = current;
        }
        if (desktop is null || !IsUnelevated(desktop))
        {
            if (current is null || !IsDesktopAlreadyAdministrator(current))
                throw new UpdateConsentUnavailableException();
            return StartConsentAsCurrentAdministrator(prepareLauncher(null), language, tray);
        }
        if (!DuplicateTokenEx(desktop, 0x02000000, IntPtr.Zero, 2, 1, out var primary))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "DuplicateTokenEx");
        using (primary)
        {
            using var identity = new WindowsIdentity(desktop.DangerousGetHandle());
            string launcher = prepareLauncher(identity.User ?? throw new UpdateConsentUnavailableException());
            var startup = new StartupInfo { Size = Marshal.SizeOf<StartupInfo>(), Desktop = @"winsta0\default" };
            var line = new StringBuilder($"\"{launcher}\" {language} {(tray ? "1" : "0")}");
            if (!CreateProcessWithTokenW(primary, 0, launcher, line, 0, IntPtr.Zero,
                    Path.GetDirectoryName(launcher)!, ref startup, out var process))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "CreateProcessWithTokenW");
            _ = CloseHandle(process.Thread);
            return Task.Run(() =>
            {
                using var handle = new SafeProcessHandle(process.Process, ownsHandle: true);
                if (WaitForSingleObject(handle, uint.MaxValue) != 0 || !GetExitCodeProcess(handle, out int status))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "GetExitCodeProcess");
                return status;
            });
        }
    }

    private static bool IsDesktopAlreadyAdministrator(SafeAccessTokenHandle desktop)
    {
        using var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var policy = machine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System");
        if (policy?.GetValue("EnableLUA") is not 0)
            return false;

        // A changed policy may still require a reboot. Require actual non-split administrator tokens.
        using var process = Process.GetCurrentProcess();
        if (!OpenProcessToken(process.SafeHandle, (uint)(TokenAccessLevels.Query | TokenAccessLevels.Duplicate), out var token))
            return false;
        using (token)
            return SameDesktopAccount(desktop, token) &&
                IsUnsplitAdministrator(desktop) && IsUnsplitAdministrator(token);
    }

    private static bool IsUnsplitAdministrator(SafeAccessTokenHandle token)
    {
        if (!ReadTokenInt(token, TokenElevationType, out int type) || type != TokenElevationTypeDefault ||
            !ReadTokenInt(token, TokenElevation, out int elevated) || elevated == 0)
            return false;
        using var identity = new WindowsIdentity(token.DangerousGetHandle());
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static async Task<int> StartConsentAsCurrentAdministrator(string launcher, string language, bool tray)
    {
        var start = new ProcessStartInfo(launcher)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(launcher)!
        };
        start.ArgumentList.Add(language);
        start.ArgumentList.Add(tray ? "1" : "0");
        using var process = Process.Start(start) ?? throw new UpdateConsentUnavailableException();
        await process.WaitForExitAsync().ConfigureAwait(false);
        return process.ExitCode;
    }

    private static SafeAccessTokenHandle? OpenDesktopToken()
    {
        IntPtr shell = GetShellWindow();
        if (shell == IntPtr.Zero || GetWindowThreadProcessId(shell, out uint processId) == 0 || processId == 0)
            return null;
        using var process = OpenProcess(0x1000, false, processId);
        return !process.IsInvalid && OpenProcessToken(process, 0xE, out var token) ? token : null;
    }

    private static bool SameDesktopAccount(SafeAccessTokenHandle desktop, SafeAccessTokenHandle current)
    {
        if (!ReadTokenInt(desktop, TokenSessionId, out int desktopSession) ||
            !ReadTokenInt(current, TokenSessionId, out int currentSession) || desktopSession != currentSession)
            return false;
        using var desktopIdentity = new WindowsIdentity(desktop.DangerousGetHandle());
        using var currentIdentity = new WindowsIdentity(current.DangerousGetHandle());
        return desktopIdentity.User is { } desktopUser && desktopUser == currentIdentity.User;
    }

    private static bool IsUnelevated(SafeAccessTokenHandle token) =>
        ReadTokenInt(token, TokenElevation, out int elevated) && elevated == 0;

    private static bool ReadTokenInt(SafeAccessTokenHandle token, int kind, out int value) =>
        GetTokenInformation(token, kind, out value, sizeof(int), out _);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        public int Size;
        public string? Reserved, Desktop, Title;
        public int X, Y, Width, Height, Columns, Rows, Fill, Flags;
        public short ShowWindow, ReservedSize;
        public IntPtr Reserved2, Input, Output, Error;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInfo
    {
        public IntPtr Process, Thread;
        public int ProcessId, ThreadId;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern SafeProcessHandle OpenProcess(uint access, bool inherit, uint process);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool OpenProcessToken(SafeProcessHandle process, uint access, out SafeAccessTokenHandle token);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool GetTokenInformation(SafeAccessTokenHandle token, int kind, out IntPtr value, int size, out int returned);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool GetTokenInformation(SafeAccessTokenHandle token, int kind, out int value, int size, out int returned);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool DuplicateTokenEx(SafeAccessTokenHandle token, uint access, IntPtr attributes,
        int impersonationLevel, int type, out SafeAccessTokenHandle primary);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    private static extern bool CreateProcessWithTokenW(SafeAccessTokenHandle token, int logonFlags, string application,
        StringBuilder commandLine, int flags, IntPtr environment, string workingDirectory, ref StartupInfo startup, out ProcessInfo process);
    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint WaitForSingleObject(SafeProcessHandle handle, uint timeout);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetExitCodeProcess(SafeProcessHandle handle, out int status);
    [DllImport("advapi32.dll")]
    private static extern int RegOpenCurrentUser(int access, out SafeRegistryHandle key);
    [DllImport("shell32.dll")]
    private static extern int SHGetKnownFolderPath(ref Guid folder, uint flags, SafeAccessTokenHandle token, out IntPtr path);
}
