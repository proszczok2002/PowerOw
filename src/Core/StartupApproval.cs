using System.Buffers.Binary;
using Microsoft.Win32;

namespace PowerOw;

internal static class StartupApproval
{
    private const string Path = RegistryEntries.Current + @"Explorer\StartupApproved\";
    internal const string Folder = "StartupFolder";

    internal static (EntryState State, EntryActions Action) Describe(StartupScope scope, string location, string name)
    {
        using var key = RegistryEntries.Open(Hive(scope), RegistryView.Registry64, Path + location);
        return IsDisabled(key?.GetValue(name)) switch
        {
            true => (EntryState.WindowsDisabled, EntryActions.Enable),
            false => (EntryState.Active, EntryActions.DisableInWindows),
            null => (EntryState.Active, EntryActions.None)
        };
    }

    internal static void Set(StartupScope scope, string location, string name, bool enabled)
    {
        var hive = Hive(scope);
        string path = Path + location;
        using var existing = RegistryEntries.Open(hive, RegistryView.Registry64, path, write: true);
        if (existing is not null)
            Write(existing);
        else
        {
            if (enabled)
                throw new StartupException(Problem.Changed);
            using var root = scope == StartupScope.User ? AccountAccess.OpenUser(RegistryView.Registry64)
                : RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var created = root.CreateSubKey(path);
            Write(created);
        }

        void Write(RegistryKey key)
        {
            object? value = key.GetValue(name);
            if (IsDisabled(value) != enabled)
                throw new StartupException(Problem.Changed);
            byte[] record = value as byte[] ?? [2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
            // Keep the flag family Windows used for this entry and clear the disable time on enable.
            record[0] = (byte)((record[0] & ~1) | (enabled ? 0 : 1));
            BinaryPrimitives.WriteInt64LittleEndian(record.AsSpan(4), enabled ? 0 : DateTime.UtcNow.ToFileTimeUtc());
            key.SetValue(name, record, RegistryValueKind.Binary);
        }
    }

    private static RegistryHive Hive(StartupScope scope) => scope == StartupScope.User
        ? RegistryHive.CurrentUser : RegistryHive.LocalMachine;

    // Settings on Windows 11 uses 0/1. Earlier Explorer records also use 2/3 and 6/7.
    internal static bool? IsDisabled(object? value) => value switch
    {
        null => false,
        byte[] { Length: 12 } blob when blob[1] == 0 && blob[2] == 0 && blob[3] == 0 => blob[0] switch
        {
            0 or 2 or 6 => false,
            1 or 3 or 7 => true,
            _ => null
        },
        _ => null
    };
}
