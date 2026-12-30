using Microsoft.Win32;
using System.IO;
using System.Security;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Self-installs this build's (see DeeplinkProtocol.UriScheme) URL protocol registration, pointing directly at this process's
/// own exe (Environment.ProcessPath - Velopack's stable "current\" path, so it survives version
/// updates without re-registering). Called once from App.OnStartup, only by the process that wins
/// the single-instance mutex (see App.xaml.cs) - mirrors FromHereInstaller.Install's timing and
/// best-effort posture exactly (every step swallows registry failures rather than surfacing them).
///
/// Debug and Release builds register different schemes, so a Debug build never takes links away from
/// an installed Release copy.
/// </summary>
internal static class DeeplinkInstaller
{
    private const string SchemeKeyPath = @"Software\Classes\" + DeeplinkProtocol.UriScheme;

    public static void Install()
    {
        var exePath = Environment.ProcessPath;
        if (exePath is null)
        {
            return;
        }

        try
        {
            using var schemeKey = Registry.CurrentUser.CreateSubKey(SchemeKeyPath);
            if (schemeKey is null)
            {
                return;
            }

            schemeKey.SetValue(null, DeeplinkProtocol.RegistrationDisplayText);
            schemeKey.SetValue("URL Protocol", string.Empty);

            using var iconKey = schemeKey.CreateSubKey("DefaultIcon");
            iconKey?.SetValue(null, $"{exePath},0");

            using var commandKey = schemeKey.CreateSubKey(@"shell\open\command");
            commandKey?.SetValue(null, $"\"{exePath}\" \"%1\"");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
        }
    }
}
