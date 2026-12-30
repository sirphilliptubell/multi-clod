namespace MultiClod.App.Deeplink;

/// <summary>
/// Operations on AppSettings.TrustedDeeplinkServers. The saved entries are plain text the user could
/// have edited by hand: one that doesn't parse trusts nothing, but is left in place so the settings
/// page can show it for removal.
/// </summary>
internal static class TrustedServerList
{
    /// <summary>A source with no server (a local file) is never trusted.</summary>
    public static bool Contains(IEnumerable<string> entries, TrustedServer? server) =>
        server is not null && entries.Any(entry => server.Equals(TrustedServer.TryParse(entry)));

    public static IReadOnlyList<string> Add(IReadOnlyList<string> entries, TrustedServer server) =>
        Contains(entries, server) ? entries : [.. entries, server.ToString()];
}
