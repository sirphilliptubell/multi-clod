using System.Net;

namespace MultiClod.App.Tests;

/// <summary>Serves canned responses by URL and records every request that would have been sent.</summary>
internal sealed class FakeHttpHandler : HttpMessageHandler
{
    private readonly Dictionary<string, Func<HttpResponseMessage>> responses = new();

    public List<string> Requests { get; } = new();

    public Func<HttpResponseMessage> this[string url]
    {
        set => this.responses[url] = value;
    }

    public static Func<HttpResponseMessage> Content(byte[] bytes) =>
        () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };

    public static Func<HttpResponseMessage> Redirect(string location) => () =>
    {
        var response = new HttpResponseMessage(HttpStatusCode.Found);
        response.Headers.Location = new Uri(location, UriKind.RelativeOrAbsolute);
        return response;
    };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!.AbsoluteUri;
        this.Requests.Add(url);
        return Task.FromResult(this.responses[url]());
    }
}
