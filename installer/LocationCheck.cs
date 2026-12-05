using System.Security.AccessControl;
using System.Security.Principal;

// Runs inside the elevated installer's private staging directory, before files are installed.
// A scheduled task and service may only use an installation path that unelevated processes cannot replace.
internal static class LocationCheck
{
    private const int UnsupportedLocation = 2;
    private const int UnsafeLocation = 3;
    private const int OccupiedLocation = 4;
    private const int AdministratorRequired = 5;
    private const int InspectionFailed = 6;
    private static readonly SecurityIdentifier Admins = new(WellKnownSidType.BuiltinAdministratorsSid, null);
    private static readonly SecurityIdentifier SystemAccount = new(WellKnownSidType.LocalSystemSid, null);
    private static readonly SecurityIdentifier Installer = new("S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464");
    private const int ReplaceDirectory = unchecked((int)0x500D0150); // replacement, permissions and reparse metadata
    private const int WriteFiles = 0x00000116; // FILE_WRITE_DATA, APPEND_DATA, WRITE_EA and WRITE_ATTRIBUTES

    private static int Main(string[] args)
    {
        if (args.Length != 1)
            return Reject(UnsupportedLocation, "validate arguments", "", "Expected one installation folder argument.");
        string stage = "check administrator token";
        string component = args[0];
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            if (!new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
                return Reject(AdministratorRequired, stage, component, "The process must run as an administrator.");
            stage = "resolve installation path";
            string folder;
            try
            {
                folder = Path.GetFullPath(component).TrimEnd(Path.DirectorySeparatorChar);
            }
            catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return Reject(UnsupportedLocation, stage, component, Describe(error));
            }
            component = folder;
            string volume = Path.GetPathRoot(folder);
            if (volume.Length != 3 || folder.Length <= volume.Length || folder.IndexOf(':', 2) >= 0)
                return Reject(UnsupportedLocation, stage, component, "Expected a folder below a local drive root.");
            stage = "read drive type";
            var drive = new DriveInfo(volume);
            DriveType driveType = drive.DriveType;
            if (driveType != DriveType.Fixed)
                return Reject(UnsupportedLocation, stage, component, $"Drive type is {driveType}.");
            stage = "check Windows directory";
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (folder.Equals(windows, StringComparison.OrdinalIgnoreCase) || folder.StartsWith(windows + "\\", StringComparison.OrdinalIgnoreCase))
                return Reject(UnsupportedLocation, stage, component, "The Windows directory and folders below it are excluded.");
            stage = "read drive file system";
            string driveFormat = drive.DriveFormat;
            if (driveFormat != "NTFS" && driveFormat != "ReFS")
                return Reject(UnsupportedLocation, stage, component, $"Drive file system is {driveFormat}.");
            stage = "list installation path components";
            var target = new DirectoryInfo(folder);
            var path = new Stack<DirectoryInfo>();
            for (DirectoryInfo? node = target; node is not null; node = node.Parent)
                path.Push(node);
            while (path.Count > 0)
            {
                var directory = path.Pop();
                component = directory.FullName;
                stage = "read directory attributes";
                FileAttributes? attributes = GetExistingAttributes(component);
                if (attributes is null)
                {
                    stage = "create directory with protected access";
                    directory.Create(ProtectedSecurity());
                    stage = "verify newly created directory attributes";
                    attributes = File.GetAttributes(component);
                }
                if ((attributes.Value & FileAttributes.ReparsePoint) != 0)
                    return Reject(UnsafeLocation, stage, component, "The path component is a reparse point.");
                if ((attributes.Value & FileAttributes.Directory) == 0)
                    return Reject(UnsupportedLocation, stage, component, "The path component is a file.");
                if (path.Count == 0)
                    break;
                stage = "validate ancestor permissions";
                if (GetProtectionProblem(directory, ReplaceDirectory) is { } ancestorProblem)
                    return Reject(UnsafeLocation, stage, component, ancestorProblem);
            }
            stage = "read installation marker attributes";
            component = Path.Combine(folder, "installed.marker");
            bool own = GetExistingAttributes(component) is { } marker && (marker & FileAttributes.Directory) == 0;
            component = folder;
            if (!own)
            {
                stage = "check whether the installation directory is empty";
                if (target.EnumerateFileSystemInfos().Any())
                    return Reject(OccupiedLocation, stage, component, "The directory has contents but no installation marker.");
                stage = "set protected installation directory permissions";
                target.SetAccessControl(ProtectedSecurity());
                target.Refresh();
                stage = "check directory contents after setting permissions";
                if (target.EnumerateFileSystemInfos().Any())
                    return Reject(OccupiedLocation, stage, component, "The directory has contents but no installation marker.");
            }
            stage = "validate installation directory permissions";
            return GetProtectionProblem(target, ReplaceDirectory | WriteFiles) is { } targetProblem
                ? Reject(UnsafeLocation, stage, component, targetProblem)
                : 0;
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return Reject(InspectionFailed, stage, component, Describe(error));
        }
    }

    private static FileAttributes? GetExistingAttributes(string path)
    {
        try
        {
            return File.GetAttributes(path);
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }

    private static string? GetProtectionProblem(DirectoryInfo directory, int dangerous)
    {
        if ((directory.Attributes & FileAttributes.ReparsePoint) != 0)
            return "The directory is a reparse point.";
        var binary = directory.GetAccessControl(AccessControlSections.Access | AccessControlSections.Owner).GetSecurityDescriptorBinaryForm();
        var descriptor = new RawSecurityDescriptor(binary, 0);
        if (descriptor.Owner is not { } owner || !Trusted(owner))
            return $"Directory owner is not trusted ({descriptor.Owner?.Value ?? "missing owner"}).";
        if (descriptor.DiscretionaryAcl is not { } acl)
            return "The directory has no discretionary access control list.";
        QualifiedAce? unsafeAce = acl.OfType<QualifiedAce>().FirstOrDefault(ace => ace.AceQualifier == AceQualifier.AccessAllowed &&
            (ace.AceFlags & AceFlags.InheritOnly) == 0 && (ace.AccessMask & dangerous) != 0 && !Trusted(ace.SecurityIdentifier));
        return unsafeAce is null ? null : $"The directory grants unsafe access to {unsafeAce.SecurityIdentifier.Value} (access mask 0x{unsafeAce.AccessMask:X8}).";
    }

    private static string Describe(Exception error) => $"{error.GetType().Name}, HRESULT 0x{error.HResult:X8}: {error.Message}";

    private static int Reject(int code, string stage, string component, string detail)
    {
        try
        {
            // Setup launches this helper from its private temporary directory and collects this optional report.
            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PowerOw.LocationCheck.log");
            using var report = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var writer = new StreamWriter(report);
            writer.WriteLine($"{stage} for \"{component}\": {detail}");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            // Failure to store diagnostics must preserve the original rejection and its exit code.
        }
        return code;
    }

    private static bool Trusted(SecurityIdentifier sid) => sid == Admins || sid == SystemAccount || sid == Installer;

    private static DirectorySecurity ProtectedSecurity()
    {
        var security = new DirectorySecurity();
        security.SetOwner(Admins);
        security.SetAccessRuleProtection(true, false);
        const InheritanceFlags descendants = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
        foreach (var sid in new[] { Admins, SystemAccount })
            security.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl, descendants, PropagationFlags.None, AccessControlType.Allow));
        security.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null),
            FileSystemRights.ReadAndExecute, descendants, PropagationFlags.None, AccessControlType.Allow));
        return security;
    }
}
