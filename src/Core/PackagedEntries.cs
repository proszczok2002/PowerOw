using System.Security.Principal;
using System.Xml.Linq;
using Microsoft.Win32;
using Windows.ApplicationModel;
using Windows.Management.Deployment;

namespace PowerOw;

internal static class PackagedEntries
{
    private const string Data = @"Software\Classes\Local Settings\" + RegistryEntries.Current + @"AppModel\SystemAppData\";
    private const string Policy = RegistryEntries.Current + @"Policies\System";
    private const string EnabledOnce = "UserEnabledStartupOnce";
    private const string DisabledTime = "LastDisabledTime";

    internal static void Enumerate(Scan scan, string? desktopSid)
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            var packages = new PackageManager().FindPackagesForUser(desktopSid ?? identity.User?.Value ?? "");
            using var policy = RegistryEntries.Open(RegistryHive.LocalMachine, RegistryView.Registry64, Policy);
            foreach (var package in packages)
            {
                try
                {
                    scan.Entries.AddRange(Describe(package, policy));
                }
                catch (Exception error) when (Faults.Expected(error) || error is ArgumentException) { scan.Unavailable.Add(StartupKind.Packaged); }
            }
        }
        catch (Exception error) when (Faults.Expected(error)) { scan.Unavailable.Add(StartupKind.Packaged); }
    }

    internal static StartupEntry? Read(EntryId id)
    {
        if (AccountAccess.Sid is not { } sid || !HasStatePath(id))
            throw new StartupException(Problem.ReadOnly);
        using var policy = RegistryEntries.Open(RegistryHive.LocalMachine, RegistryView.Registry64, Policy);
        return new PackageManager().FindPackagesForUser(sid, id.Site).SelectMany(package => Describe(package, policy))
            .FirstOrDefault(entry => entry.Id.Key.Equals(id.Key, StringComparison.OrdinalIgnoreCase));
    }

    private static IEnumerable<StartupEntry> Describe(Package package, RegistryKey? policy)
    {
        if (package.IsFramework || package.IsResourcePackage)
            yield break;
        string directory = package.InstalledLocation.Path;
        string manifestPath = Path.Combine(directory, "AppxManifest.xml");
        if (!File.Exists(manifestPath))
            yield break;
        using var manifest = File.OpenRead(manifestPath);
        var document = XDocument.Load(manifest);
        foreach (var node in document.Descendants().Where(item => item.Name.LocalName == "StartupTask"))
        {
            var extension = node.Parent;
            if ((string?)extension?.Attribute("Category") != "windows.startupTask")
                continue;
            string? task = (string?)node.Attribute("TaskId");
            if (string.IsNullOrWhiteSpace(task))
                continue;
            string? name = (string?)node.Attribute("DisplayName");
            if (string.IsNullOrWhiteSpace(name) || name.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
                name = task;
            string file = (string?)extension?.Attribute("Executable") ?? "";
            string? target = file.Length == 0 ? null : Path.GetFullPath(Path.Combine(directory, file));
            if (target is not null && !target.StartsWith(Path.TrimEndingDirectorySeparator(directory) + "\\", StringComparison.OrdinalIgnoreCase))
                target = null;
            var id = new EntryId(StartupKind.Packaged, StartupScope.User, package.Id.FamilyName, task);
            var (state, action) = AccountAccess.Run(() => DescribeState(id, node, policy));
            yield return new StartupEntry(id, name, manifestPath, file, target, state, action,
                $"{package.Id.FullName}|{id.Key}|{state}|{action}", package.Id.FamilyName);
        }
    }

    private static (EntryState State, EntryActions Action) DescribeState(EntryId id, XElement node, RegistryKey? policy)
    {
        bool supported = HasStatePath(id);
        bool editable = supported && AccountAccess.Available && UserConfigurable(node, policy);
        using var key = supported ? OpenState(id) : null;
        object? raw = key?.GetValue("State");
        var state = raw switch
        {
            null when editable => EntryState.WindowsDisabled,
            0 or 1 or 3 => EntryState.WindowsDisabled,
            2 or 4 => EntryState.Active,
            _ => EntryState.ReadOnly
        };
        if (!editable)
            return (state, EntryActions.None);
        return (state, raw switch
        {
            null or 0 or 1 when key?.GetValue(EnabledOnce) is null or 0 or 1 => EntryActions.Enable,
            2 when key?.GetValue(DisabledTime) is null or long => EntryActions.DisableInWindows,
            _ => EntryActions.None
        });
    }

    private static bool UserConfigurable(XElement node, RegistryKey? policy)
    {
        if (node.Attributes().Any(attribute => attribute.Name.LocalName == "UserConfigurable" && attribute.Value is "false" or "0"))
            return false;
        string ns = node.Name.NamespaceName;
        string? type = ns.StartsWith("http://schemas.microsoft.com/appx/manifest/desktop/windows10", StringComparison.Ordinal) ? "FullTrust"
            : ns.StartsWith("http://schemas.microsoft.com/appx/manifest/uap/windows10/", StringComparison.Ordinal) ? "Uwp" : null;
        return type is not null && policy?.GetValue($"Support{type}StartupTasks") is null or 1
            && policy?.GetValue($"Enable{type}StartupTasks") is null or 2;
    }

    internal static void SetWindowsStartup(StartupEntry entry, bool enabled)
    {
        if (!AccountAccess.Available || !HasStatePath(entry.Id))
            throw new StartupException(Problem.ReadOnly);
        using var key = OpenState(entry.Id, write: true)
            ?? (enabled ? CreateStateKey(entry.Id) : throw new StartupException(Problem.Changed));
        object? state = key.GetValue("State");
        string detail = enabled ? EnabledOnce : DisabledTime;
        object? before = key.GetValue(detail);
        if (enabled ? state is not (null or 0 or 1) || before is not (null or 0 or 1) : state is not 2 || before is not (null or long))
            throw new StartupException(Problem.Changed);

        // AppModel stores user-off as 1 and user-on as 2. A newly installed package can lack a task key.
        object after = enabled ? (object)1 : DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var kind = enabled ? RegistryValueKind.DWord : RegistryValueKind.QWord;
        bool changed = !Equals(before, after);
        if (changed)
            key.SetValue(detail, after, kind);
        try
        {
            if (!Equals(key.GetValue("State"), state))
                throw new StartupException(Problem.Changed);
            key.SetValue("State", enabled ? 2 : 1, RegistryValueKind.DWord);
        }
        catch (Exception error) when (Faults.Expected(error))
        {
            if (changed && Equals(key.GetValue("State"), state) && Equals(key.GetValue(detail), after))
            {
                if (before is null)
                    key.DeleteValue(detail, throwOnMissingValue: false);
                else
                    key.SetValue(detail, before, kind);
            }
            throw;
        }
    }

    private static RegistryKey? OpenState(EntryId id, bool write = false) =>
        RegistryEntries.Open(RegistryHive.CurrentUser, RegistryView.Registry64, StatePath(id), write);

    private static RegistryKey CreateStateKey(EntryId id)
    {
        using var user = AccountAccess.OpenUser(RegistryView.Registry64);
        return user.CreateSubKey(StatePath(id));
    }

    private static string StatePath(EntryId id) => $@"{Data}{id.Site}\{id.Name}";

    private static bool HasStatePath(EntryId id) => id is { Kind: StartupKind.Packaged, Scope: StartupScope.User }
        && ValidSegment(id.Site) && ValidSegment(id.Name);

    private static bool ValidSegment(string value) => value.Length is > 0 and <= 255
        && value.IndexOfAny(['\\', '/', '\0']) < 0;
}
