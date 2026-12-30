using System.Globalization;

namespace MultiClod.App.Deeplink;

internal enum TrustedServerKind
{
    Http,
    Https,
    NetworkShare,
}

/// <summary>
/// The server a deeplink source lives on, and the unit of trust: "https://host", "http://host:8080"
/// or "\\host". Two are equal only if type, host and port all match, so record equality is the whole
/// trust rule - no wildcards, no subdomains, and https:// never implies http:// (whose responses can
/// be altered in transit). Host is always lower case, and in ASCII (xn--) form for web servers.
/// </summary>
internal sealed record TrustedServer
{
    private const string NetworkPrefix = @"\\";

    private TrustedServer(TrustedServerKind kind, string host, int port)
    {
        this.Kind = kind;
        this.Host = host;
        this.Port = port;
    }

    public TrustedServerKind Kind { get; }

    public string Host { get; }

    /// <summary>Always 0 for a network share.</summary>
    public int Port { get; }

    /// <summary>
    /// Accepts what the settings page and settings.json hold: a bare server, or any longer address
    /// on it, which is reduced to its server.
    /// </summary>
    public static TrustedServer? TryParse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var trimmed = text.Trim();
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) && FromWebUri(uri) is { } webServer)
        {
            return webServer;
        }

        var path = trimmed.Replace('/', '\\');
        return path.StartsWith(NetworkPrefix, StringComparison.Ordinal)
            ? FromNetworkHost(path[NetworkPrefix.Length..].Split('\\')[0])
            : null;
    }

    /// <summary>Null unless <paramref name="uri"/> is an http(s) address with a real host name.</summary>
    public static TrustedServer? FromWebUri(Uri uri)
    {
        TrustedServerKind kind;
        if (uri.Scheme == Uri.UriSchemeHttps)
        {
            kind = TrustedServerKind.Https;
        }
        else if (uri.Scheme == Uri.UriSchemeHttp)
        {
            kind = TrustedServerKind.Http;
        }
        else
        {
            return null;
        }

        var host = uri.IdnHost.ToLowerInvariant();
        return Uri.CheckHostName(host) is UriHostNameType.Dns or UriHostNameType.IPv4 or UriHostNameType.IPv6
            ? new TrustedServer(kind, host, uri.Port)
            : null;
    }

    /// <summary>
    /// The host is kept whole, including a WebDAV suffix such as "host@SSL@443" - that reaches a
    /// different service, so it isn't the same server as plain "host".
    /// </summary>
    public static TrustedServer? FromNetworkHost(string host)
    {
        var isValid = host.Length > 0
            && host is not ("." or ".." or "?")
            && host.IndexOfAny(['*', '?', '"', '<', '>', '|', ':']) < 0
            && !host.Any(c => char.IsWhiteSpace(c)
                || char.GetUnicodeCategory(c) is UnicodeCategory.Control or UnicodeCategory.Format);

        return isValid ? new TrustedServer(TrustedServerKind.NetworkShare, host.ToLowerInvariant(), 0) : null;
    }

    /// <summary>Round-trips through <see cref="TryParse"/>. Shown to the user and saved as is.</summary>
    public override string ToString()
    {
        if (this.Kind == TrustedServerKind.NetworkShare)
        {
            return NetworkPrefix + this.Host;
        }

        var (scheme, defaultPort) = this.Kind == TrustedServerKind.Https ? ("https", 443) : ("http", 80);
        var host = this.Host.Contains(':') ? $"[{this.Host}]" : this.Host;
        return this.Port == defaultPort ? $"{scheme}://{host}" : $"{scheme}://{host}:{this.Port}";
    }
}
