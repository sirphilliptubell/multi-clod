namespace MultiClod.App.Deeplink;

/// <summary>
/// One URL scheme the app registers with Windows - see <see cref="UrlProtocols"/>.
/// </summary>
internal readonly record struct UrlProtocol(string Scheme, string DisplayText)
{
    public string RegistryKeyPath => @"Software\Classes\" + this.Scheme;
}

/// <summary>
/// The single list of URL schemes the app owns. Both spellings are registered and every link
/// action (see <see cref="UrlLinkRouter"/>) works on both, so adding or retiring a scheme is a
/// one-line change here: <see cref="UrlProtocolInstaller"/> registers every entry and
/// App.ParseActivationArgument recognizes a launch argument by asking <see cref="IsRegisteredScheme"/>.
/// See docs/url-protocols.md.
/// </summary>
internal static class UrlProtocols
{
    /// <summary>The scheme used when the app generates an example link for the user to copy.</summary>
    public const string PreferredScheme = "multiclod";

    public static IReadOnlyList<UrlProtocol> All { get; } =
    [
        new UrlProtocol("multi-clod", "URL:Multi-Clod Protocol"),
        new UrlProtocol(PreferredScheme, "URL:Multi-Clod Protocol"),
    ];

    public static bool IsRegisteredScheme(string? scheme)
    {
        if (string.IsNullOrEmpty(scheme))
        {
            return false;
        }

        foreach (var protocol in All)
        {
            if (string.Equals(protocol.Scheme, scheme, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// True when <paramref name="argument"/> is an absolute URL on one of the registered schemes -
    /// the shape Windows passes as the single "%1" launch argument.
    /// </summary>
    public static bool IsLinkArgument(string argument) =>
        Uri.TryCreate(argument, UriKind.Absolute, out var uri) && IsRegisteredScheme(uri.Scheme);

    // The "%1" is replaced by Windows with the clicked link, quoted so a link containing spaces
    // still arrives as one argument.
    public static string BuildOpenCommand(string exePath) => $"\"{exePath}\" \"%1\"";
}
