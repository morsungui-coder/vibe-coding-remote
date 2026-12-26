// RemoteMate Community, 2026-12-26. SPDX-License-Identifier: GPL-3.0-only
using Microsoft.Win32;

namespace RemoteBuddy.App.Services;

// A separate, explicitly enabled current-user setting. Never edit another edition's task.
internal static class CommunityStartup
{
    internal const string ValueName = "RemoteMateCommunity";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    internal static string Command(string path) => "\"" + path + "\" --minimized";

    public static bool IsLaunchAtStartupEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return Environment.ProcessPath is { } path && key?.GetValue(ValueName) is string saved &&
                string.Equals(saved, Command(path), StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception) { return false; }
    }

    public static bool SetLaunchAtStartup(bool enabled)
    {
        try
        {
            if (Environment.ProcessPath is not { } path) return false;
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (enabled) key.SetValue(ValueName, Command(path), RegistryValueKind.String);
            else if (IsLaunchAtStartupEnabled()) key.DeleteValue(ValueName, false);
            return IsLaunchAtStartupEnabled() == enabled;
        }
        catch (Exception) { return false; }
    }
}
