using MultiClod.Shared;

namespace MultiClod.App.Activation;

/// <summary>
/// Wire format for handing an <see cref="ActivationRequest"/> from a second launch to the running
/// instance over the named pipe: one line, "FH\t&lt;directory&gt;" / "URL\t&lt;link&gt;", or empty
/// for "just come to the foreground" (request is null). Kept deliberately simple (a short kind tag
/// + tab) rather than e.g. JSON, since this pipe only ever carries this one shape between two
/// copies of this same app. A tag it does not recognize - e.g. one sent by a not-yet-updated copy
/// during an auto-update - decodes to null, i.e. just bringing the window forward.
/// </summary>
public static class ActivationRequestPipeCodec
{
    public const string UrlLinkTag = "URL";

    public static string Encode(ActivationRequest? request)
    {
        if (request is not { } value)
        {
            return string.Empty;
        }

        var tag = value.Kind == ActivationRequestKind.FromHere ? FromHereProtocol.FromHereTag : UrlLinkTag;
        return $"{tag}\t{value.Payload}";
    }

    public static ActivationRequest? Decode(string? line)
    {
        if (string.IsNullOrEmpty(line))
        {
            return null;
        }

        var separatorIndex = line.IndexOf('\t');
        if (separatorIndex < 0)
        {
            return null;
        }

        var tag = line[..separatorIndex];
        var payload = line[(separatorIndex + 1)..];
        return tag switch
        {
            FromHereProtocol.FromHereTag => ActivationRequest.FromHere(payload),
            UrlLinkTag => ActivationRequest.UrlLink(payload),
            _ => null,
        };
    }
}
