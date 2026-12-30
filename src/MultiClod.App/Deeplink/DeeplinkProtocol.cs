namespace MultiClod.App.Deeplink;

/// <summary>
/// Constants for this app's URI scheme - "multi-clod://open-session-log?url=&lt;source&gt;"
/// launches/activates the app and imports a shared Claude Code session transcript zip from
/// &lt;source&gt; (an http(s) URL, a UNC path, or a local path). See DeeplinkInstaller for the
/// registry registration and DeeplinkUri for parsing an incoming launch argument.
/// </summary>
internal static class DeeplinkProtocol
{
    // A scheme can only have one owner per user, so Debug builds get their own - otherwise
    // running one would take real multi-clod:// links away from an installed Release copy.
#if DEBUG
    public const string UriScheme = "multi-clod-debug";

    public const string RegistrationDisplayText = "URL:Multi-Clod Session Log Protocol (Debug)";
#else
    public const string UriScheme = "multi-clod";

    public const string RegistrationDisplayText = "URL:Multi-Clod Session Log Protocol";
#endif

    public const string OpenSessionLogHost = "open-session-log";

    public const string SourceQueryParameterName = "url";
}
