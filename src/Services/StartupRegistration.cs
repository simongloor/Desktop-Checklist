using Microsoft.Win32;

namespace DesktopChecklist.Services;

/// <summary>
/// Starts the app when the current user signs in.
/// It can still be turned off under "Startup apps" in Task Manager.
/// </summary>
public static class StartupRegistration
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static void Register(string appName)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        key.SetValue(appName, $"\"{Environment.ProcessPath}\"");
    }
}
