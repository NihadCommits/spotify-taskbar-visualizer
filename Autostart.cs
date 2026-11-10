using Microsoft.Win32;

namespace SpotifyTaskbarVisualizer;

// Per-user autostart entry, no admin rights needed. Points to the exe that is currently running.
internal static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
    private const string ValueName = "SpotifyTaskbarVisualizer";

    // The "enabled" marker Task Manager writes. Overrides an earlier disable there, which would keep Explorer from starting the entry.
    private static readonly byte[] Enabled = [2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

    public static bool IsEnabled
    {
        get
        {
            using var run = Registry.CurrentUser.OpenSubKey(RunKey);
            using var approved = Registry.CurrentUser.OpenSubKey(ApprovedKey);
            // An odd first byte means it was disabled in Task Manager.
            return run?.GetValue(ValueName) != null
                && (approved?.GetValue(ValueName) is not byte[] { Length: > 0 } state || state[0] % 2 == 0);
        }
        set
        {
            using var run = Registry.CurrentUser.CreateSubKey(RunKey);
            using var approved = Registry.CurrentUser.CreateSubKey(ApprovedKey);
            if (value)
            {
                run.SetValue(ValueName, $"\"{Environment.ProcessPath}\"");
                approved.SetValue(ValueName, Enabled, RegistryValueKind.Binary);
            }
            else
            {
                run.DeleteValue(ValueName, throwOnMissingValue: false);
                approved.DeleteValue(ValueName, throwOnMissingValue: false);
            }
        }
    }
}
