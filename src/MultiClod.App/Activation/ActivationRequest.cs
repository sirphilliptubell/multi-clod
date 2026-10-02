namespace MultiClod.App.Activation;

/// <summary>
/// Which of the app's launch-time activation paths a request came from - see
/// <see cref="ActivationRequestQueue"/>.
/// </summary>
public enum ActivationRequestKind
{
    FromHere,
    UrlLink,
}

/// <summary>
/// A single activation request carried through <see cref="ActivationRequestQueue"/>: either a
/// "from-here" working directory (Kind == FromHere, Payload is the directory) or a clicked link
/// (Kind == UrlLink, Payload is the raw multi-clod:// or multiclod:// URL, parsed later on the UI
/// thread by UrlLinkRouter so a malformed link can be reported to the user). A null
/// ActivationRequest? (not a case of this type) still means "just come to foreground" - see
/// ActivationRequestQueue's own remarks.
/// </summary>
public readonly record struct ActivationRequest(ActivationRequestKind Kind, string Payload)
{
    public static ActivationRequest FromHere(string directory) => new(ActivationRequestKind.FromHere, directory);

    public static ActivationRequest UrlLink(string url) => new(ActivationRequestKind.UrlLink, url);
}
