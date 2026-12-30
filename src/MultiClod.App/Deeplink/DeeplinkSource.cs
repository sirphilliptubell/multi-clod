using System.Globalization;
using System.IO;
using System.Text;

namespace MultiClod.App.Deeplink;

internal enum DeeplinkSourceKind
{
    Web,
    NetworkShare,
    LocalFile,
}

/// <summary>
/// A deeplink's source, parsed once so that what the user approves is exactly what gets fetched -
/// the trust check, prompt, fetcher and import key all use this rather than the link's raw text.
/// Parsing is purely textual: touching a network path at all (even File.Exists) already contacts
/// its server, which must not happen before the user has agreed to it.
/// </summary>
internal sealed class DeeplinkSource
{
    private DeeplinkSource(DeeplinkSourceKind kind, string address, Uri? webUri, TrustedServer? server)
    {
        this.Kind = kind;
        this.Address = address;
        this.WebUri = webUri;
        this.Server = server;
    }

    public DeeplinkSourceKind Kind { get; }

    /// <summary>The canonical URL or full path. Use <see cref="ToDisplayText"/> to show it.</summary>
    public string Address { get; }

    /// <summary>Non-null only for <see cref="DeeplinkSourceKind.Web"/>.</summary>
    public Uri? WebUri { get; }

    /// <summary>Null only for <see cref="DeeplinkSourceKind.LocalFile"/>, which has no server to trust.</summary>
    public TrustedServer? Server { get; }

    /// <summary>Null for anything but an http(s) address, a \\server\share path or a full local path.</summary>
    public static DeeplinkSource? TryParse(string rawSource)
    {
        var trimmed = rawSource.Trim();

        return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                ? FromWebUri(uri)
                : FromPath(trimmed);
    }

    public static DeeplinkSource? FromWebUri(Uri uri)
    {
        if (TrustedServer.FromWebUri(uri) is not { } server)
        {
            return null;
        }

        // A look-alike host is only recognizable in its xn-- form.
        var canonical = uri.HostNameType == UriHostNameType.Dns && uri.Host != uri.IdnHost
            ? new UriBuilder(uri) { Host = uri.IdnHost }.Uri
            : uri;
        return new DeeplinkSource(DeeplinkSourceKind.Web, canonical.AbsoluteUri, canonical, server);
    }

    /// <summary>
    /// Escapes invisible characters (line breaks, right-to-left overrides and the like), which could
    /// otherwise make an address look like a different one.
    /// </summary>
    public static string ToDisplayText(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            var isInvisible = char.GetUnicodeCategory(c) is UnicodeCategory.Control or UnicodeCategory.Format
                or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;
            if (isInvisible)
            {
                result.Append(CultureInfo.InvariantCulture, $"\\u{(int)c:X4}");
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    private static DeeplinkSource? FromPath(string rawPath)
    {
        // Windows accepts either slash, so //server/share is a network path too.
        var path = rawPath.Replace('/', '\\');

        TrustedServer? server = null;
        string requiredPrefix;
        if (path.StartsWith(@"\\", StringComparison.Ordinal))
        {
            // Device paths (\\?\ and \\.\) are turned away here: neither is a valid host name.
            var segments = path[2..].Split('\\');
            server = TrustedServer.FromNetworkHost(segments[0]);
            if (server is null || segments.Length < 2 || segments[1] is "" or "." or "..")
            {
                return null;
            }

            requiredPrefix = $@"\\{segments[0]}\{segments[1]}";
        }
        else if (path.Length > 3 && char.IsAsciiLetter(path[0]) && path[1] == ':' && path[2] == '\\')
        {
            requiredPrefix = path[..3];
        }
        else
        {
            return null;
        }

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(path);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }

        // Resolving ".." can't climb above the drive or share, but a reserved name such as
        // C:\logs\NUL can resolve to a device instead.
        if (!fullPath.StartsWith(requiredPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var kind = server is null ? DeeplinkSourceKind.LocalFile : DeeplinkSourceKind.NetworkShare;
        return new DeeplinkSource(kind, fullPath, webUri: null, server);
    }
}
