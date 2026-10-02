namespace MultiClod.App.Deeplink;

/// <summary>
/// One supported link action: its route (host + path, independent of the scheme), a human
/// description, an example URL, and the parser that validates its query. The router, the
/// unknown-action message and docs/url-protocols.md all describe actions from this one definition.
/// </summary>
internal sealed class UrlLinkAction
{
    public UrlLinkAction(
        string route,
        string description,
        string exampleQuery,
        Func<IReadOnlyList<KeyValuePair<string, string>>, string, UrlLinkResult> parse)
    {
        this.Route = route;
        this.Description = description;
        this.ExampleUrl = $"{UrlProtocols.PreferredScheme}://{route}?{exampleQuery}";
        this.Parse = parse;
    }

    /// <summary>Host + path, lower-case, no trailing slash - e.g. "sessions/start/batch".</summary>
    public string Route { get; }

    public string Description { get; }

    public string ExampleUrl { get; }

    /// <summary>Takes the decoded query pairs and this action's example URL (for rejections).</summary>
    public Func<IReadOnlyList<KeyValuePair<string, string>>, string, UrlLinkResult> Parse { get; }
}
