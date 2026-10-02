namespace MultiClod.App.Deeplink;

/// <summary>
/// What <see cref="UrlLinkRouter.Parse"/> made of an incoming link: a validated action to run, or
/// a rejection carrying the reason (and, when the action was recognized but its parameters were
/// wrong, a corrected example URL) to show the user.
/// </summary>
internal abstract record UrlLinkResult;

internal sealed record OpenSessionLogLink(string Source) : UrlLinkResult;

internal sealed record StartBatchLink(string Source, string? ProjectName) : UrlLinkResult
{
    public UrlSourceKind SourceKind => UrlSourceKinds.Classify(this.Source);
}

internal sealed record RejectedLink(string Reason, string? ExampleUrl) : UrlLinkResult;

/// <summary>How a link's source is reached - drives the confirm dialog's warning line.</summary>
internal enum UrlSourceKind
{
    Https,
    Http,
    Local,
}

internal static class UrlSourceKinds
{
    public static UrlSourceKind Classify(string source)
    {
        if (Uri.TryCreate(source, UriKind.Absolute, out var uri))
        {
            if (uri.Scheme == Uri.UriSchemeHttps)
            {
                return UrlSourceKind.Https;
            }

            if (uri.Scheme == Uri.UriSchemeHttp)
            {
                return UrlSourceKind.Http;
            }
        }

        return UrlSourceKind.Local;
    }

    /// <summary>The warning shown next to the source, or null when the source is https.</summary>
    public static string? DescribeWarning(UrlSourceKind kind) => kind switch
    {
        UrlSourceKind.Http => "This download is not encrypted (http).",
        UrlSourceKind.Local => "This is a local or network file, not a download.",
        _ => null,
    };
}
