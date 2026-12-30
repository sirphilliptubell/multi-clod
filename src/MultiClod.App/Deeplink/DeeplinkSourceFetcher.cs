using System.IO;
using System.Net;
using System.Net.Http;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Fetches a deeplink's source (an http(s) URL, downloaded via HttpClient; a UNC or local path,
/// read directly - no network) into a local file so SafeZipExtractor can open it as a zip. Enforces
/// MaxSourceBytes against both any advertised size (Content-Length / FileInfo.Length) and the
/// actual byte count read, so a response/file that lies about (or omits) its size can't bypass it.
/// Redirects are followed by hand: each new server needs its own approval before it is contacted,
/// or a trusted server that redirects anywhere would bypass the user's trusted list.
/// </summary>
internal static class DeeplinkSourceFetcher
{
    private const long MaxSourceBytes = 200L * 1024 * 1024;
    private const int CopyBufferSize = 81920;
    private const int MaxRedirects = 10;
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromMinutes(2);

    // A single static instance avoids per-request socket exhaustion (standard HttpClient guidance)
    // - this is the only HTTP call site in the app.
    private static readonly HttpClient SharedHttpClient = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = RequestTimeout };

    /// <summary>
    /// <paramref name="source"/> must already be approved. <paramref name="approveRedirect"/> is asked
    /// about each further server; refusing throws <see cref="DeeplinkDeclinedException"/>.
    /// <paramref name="httpClient"/> is for tests, and must not follow redirects itself.
    /// </summary>
    public static async Task FetchToFileAsync(
        DeeplinkSource source,
        string destinationFilePath,
        Func<DeeplinkSource, Task<bool>> approveRedirect,
        IProgress<DeeplinkFetchProgress>? progress,
        CancellationToken cancellationToken,
        HttpClient? httpClient = null)
    {
        if (source.Kind == DeeplinkSourceKind.Web)
        {
            await FetchHttpAsync(httpClient ?? SharedHttpClient, source, destinationFilePath, approveRedirect, progress, cancellationToken);
        }
        else
        {
            FetchLocal(source.Address, destinationFilePath, progress);
        }
    }

    private static async Task FetchHttpAsync(
        HttpClient httpClient,
        DeeplinkSource source,
        string destinationFilePath,
        Func<DeeplinkSource, Task<bool>> approveRedirect,
        IProgress<DeeplinkFetchProgress>? progress,
        CancellationToken cancellationToken)
    {
        var uri = source.WebUri!;
        try
        {
            using var response = await SendFollowingRedirectsAsync(httpClient, source, approveRedirect, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength;
            if (totalBytes > MaxSourceBytes)
            {
                throw new DeeplinkImportException(
                    $"The file at {uri} is too large ({totalBytes} bytes, max {MaxSourceBytes / (1024 * 1024)} MB).");
            }

            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var destination = File.Create(destinationFilePath);

            var buffer = new byte[CopyBufferSize];
            var bytesRead = 0L;
            int read;
            while ((read = await responseStream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                bytesRead += read;
                if (bytesRead > MaxSourceBytes)
                {
                    throw new DeeplinkImportException(
                        $"The file at {uri} exceeded the {MaxSourceBytes / (1024 * 1024)} MB download limit.");
                }

                await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                progress?.Report(new DeeplinkFetchProgress(bytesRead, totalBytes));
            }
        }
        catch (HttpRequestException ex)
        {
            throw new DeeplinkImportException($"Could not download the session from {uri}: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DeeplinkImportException($"Timed out downloading the session from {uri}.", ex);
        }
    }

    private static async Task<HttpResponseMessage> SendFollowingRedirectsAsync(
        HttpClient httpClient,
        DeeplinkSource source,
        Func<DeeplinkSource, Task<bool>> approveRedirect,
        CancellationToken cancellationToken)
    {
        var approvedServers = new HashSet<TrustedServer> { source.Server! };
        var current = source;

        for (var redirects = 0; redirects <= MaxRedirects; redirects++)
        {
            var response = await httpClient.GetAsync(current.WebUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!IsRedirect(response.StatusCode) || response.Headers.Location is not { } location)
            {
                return response;
            }

            response.Dispose();

            var next = ResolveRedirect(current, location);
            if (!approvedServers.Contains(next.Server!))
            {
                if (!await approveRedirect(next))
                {
                    throw new DeeplinkDeclinedException();
                }

                approvedServers.Add(next.Server!);
            }

            current = next;
        }

        throw new DeeplinkImportException($"{source.Address} redirected too many times (max {MaxRedirects}).");
    }

    private static bool IsRedirect(HttpStatusCode statusCode) => statusCode
        is HttpStatusCode.MovedPermanently
        or HttpStatusCode.Found
        or HttpStatusCode.SeeOther
        or HttpStatusCode.TemporaryRedirect
        or HttpStatusCode.PermanentRedirect;

    private static DeeplinkSource ResolveRedirect(DeeplinkSource current, Uri location)
    {
        if (!Uri.TryCreate(current.WebUri, location, out var target) || DeeplinkSource.FromWebUri(target) is not { } next)
        {
            throw new DeeplinkImportException($"{current.Server} redirected to something that isn't a web address.");
        }

        if (current.Server!.Kind == TrustedServerKind.Https && next.Server!.Kind == TrustedServerKind.Http)
        {
            throw new DeeplinkImportException(
                $"{current.Server} redirected to an insecure address ({next.Server}). Multi-Clod doesn't follow redirects from https:// to http://.");
        }

        return next;
    }

    private static void FetchLocal(string source, string destinationFilePath, IProgress<DeeplinkFetchProgress>? progress)
    {
        try
        {
            progress?.Report(new DeeplinkFetchProgress(0, null));

            var info = new FileInfo(source);
            if (!info.Exists)
            {
                throw new DeeplinkImportException($"Could not find a file at {source}.");
            }

            if (info.Length > MaxSourceBytes)
            {
                throw new DeeplinkImportException(
                    $"The file at {source} is too large ({info.Length} bytes, max {MaxSourceBytes / (1024 * 1024)} MB).");
            }

            File.Copy(source, destinationFilePath, overwrite: true);
            progress?.Report(new DeeplinkFetchProgress(info.Length, info.Length));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new DeeplinkImportException($"Could not read the file at {source}: {ex.Message}", ex);
        }
    }
}
