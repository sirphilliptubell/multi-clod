using System.IO;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Maps a clicked multi-clod:// or multiclod:// link to a validated action. The action is
/// identified by host + path (the "//" authority marker makes Uri parse the first segment as
/// Uri.Host regardless of the scheme being custom), never by scheme, so both schemes behave
/// identically. Never throws and never returns null: anything it cannot act on comes back as a
/// <see cref="RejectedLink"/> with a reason the UI can show verbatim. See docs/url-protocols.md.
/// </summary>
internal static class UrlLinkRouter
{
    private const string OpenSessionLogRoute = "open-session-log";
    private const string StartBatchRoute = "sessions/start/batch";

    public static IReadOnlyList<UrlLinkAction> Actions { get; } =
    [
        new UrlLinkAction(
            OpenSessionLogRoute,
            "Opens a shared Claude Code session transcript zip read-only.",
            "url=" + Uri.EscapeDataString("https://example.com/session.zip"),
            ParseOpenSessionLog),
        new UrlLinkAction(
            StartBatchRoute,
            "Downloads a Batch Start workbook (.xlsx) and opens Batch Start with it loaded.",
            "uri=" + Uri.EscapeDataString("https://example.com/plan.xlsx") + "&project=MyProject",
            ParseStartBatch),
    ];

    public static UrlLinkResult Parse(string rawUrl)
    {
        if (!Uri.TryCreate(rawUrl, UriKind.Absolute, out var uri) || !UrlProtocols.IsRegisteredScheme(uri.Scheme))
        {
            return new RejectedLink($"\"{rawUrl}\" is not a multi-clod link.", null);
        }

        var route = (uri.Host + uri.AbsolutePath).Trim('/').ToLowerInvariant();
        foreach (var action in Actions)
        {
            if (route == action.Route)
            {
                return action.Parse(ParseQuery(uri.Query), action.ExampleUrl);
            }
        }

        var supported = string.Join(", ", Actions.Select(a => a.Route));
        return new RejectedLink($"Unknown link action \"{route}\". Supported actions: {supported}.", null);
    }

    private static List<KeyValuePair<string, string>> ParseQuery(string query)
    {
        var pairs = new List<KeyValuePair<string, string>>();
        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separatorIndex = pair.IndexOf('=');
            if (separatorIndex < 0)
            {
                continue;
            }

            pairs.Add(new(
                Uri.UnescapeDataString(pair[..separatorIndex]),
                Uri.UnescapeDataString(pair[(separatorIndex + 1)..])));
        }

        return pairs;
    }

    // Reads the single value of a required parameter, or an error message when it is absent, empty
    // or given more than once (ambiguous - guessing which one the author meant would be worse than
    // asking them to fix the link).
    private static bool TryReadRequired(
        IReadOnlyList<KeyValuePair<string, string>> query,
        string name,
        out string value,
        out string? error)
    {
        value = string.Empty;
        error = null;

        var matches = query.Where(p => string.Equals(p.Key, name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (matches.Count == 0 || matches[0].Value.Trim().Length == 0)
        {
            error = $"The \"{name}\" parameter is required.";
            return false;
        }

        if (matches.Count > 1)
        {
            error = $"The \"{name}\" parameter was given more than once.";
            return false;
        }

        value = matches[0].Value.Trim();
        return true;
    }

    private static UrlLinkResult ParseOpenSessionLog(IReadOnlyList<KeyValuePair<string, string>> query, string example)
    {
        if (!TryReadRequired(query, "url", out var source, out var error))
        {
            return new RejectedLink(error!, example);
        }

        return new OpenSessionLogLink(source);
    }

    private static UrlLinkResult ParseStartBatch(IReadOnlyList<KeyValuePair<string, string>> query, string example)
    {
        if (!TryReadRequired(query, "uri", out var rawSource, out var error))
        {
            return new RejectedLink(error!, example);
        }

        if (!TryNormalizeWorkbookSource(rawSource, out var source, out error))
        {
            return new RejectedLink(error!, example);
        }

        var project = query
            .FirstOrDefault(p => string.Equals(p.Key, "project", StringComparison.OrdinalIgnoreCase))
            .Value?.Trim();

        return new StartBatchLink(source, string.IsNullOrEmpty(project) ? null : project);
    }

    // Accepts an http(s) URL, a file:// URL, a UNC path or a local path (a bare "C:\x" or
    // "\\server\x" also parses as a file Uri). The ".xlsx" test looks at the path only - for http(s)
    // that means ignoring "?sig=..." and "#fragment" - and is case-insensitive. A file Uri is
    // normalized to its plain path so the fetcher treats it as a local copy.
    private static bool TryNormalizeWorkbookSource(string raw, out string source, out string? error)
    {
        source = string.Empty;
        error = null;

        if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri))
        {
            error = $"\"{raw}\" is not an absolute URL or file path.";
            return false;
        }

        string path;
        if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        {
            path = uri.AbsolutePath;
            source = uri.ToString();
        }
        else if (uri.IsFile)
        {
            path = uri.LocalPath;
            source = uri.LocalPath;
        }
        else
        {
            error = $"The source scheme \"{uri.Scheme}\" is not supported. Use http, https, a UNC path or a local path.";
            return false;
        }

        if (!path.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            var extension = Path.GetExtension(path);
            error = extension.Length == 0
                ? "The source must be an .xlsx workbook, but its path has no file extension."
                : $"The source must be an .xlsx workbook, but its path ends in \"{extension}\".";
            return false;
        }

        return true;
    }
}
