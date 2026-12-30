using System.Text;
using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class DeeplinkSourceFetcherTests
{
    private const string Start = "https://a.test/s.zip";

    private readonly FakeHttpHandler handler = new();
    private readonly List<string> asked = new();

    [Test]
    public async Task SameServerRedirect_ContinuesWithoutAsking()
    {
        this.handler[Start] = FakeHttpHandler.Redirect("/other.zip");
        this.handler["https://a.test/other.zip"] = FakeHttpHandler.Content("data"u8.ToArray());

        await Assert.That(await this.FetchAsync()).IsEqualTo("data");
        await Assert.That(this.asked).IsEmpty();
    }

    [Test]
    public async Task NewServer_IsNotContactedBeforeApproval()
    {
        this.handler[Start] = FakeHttpHandler.Redirect("https://b.test/s.zip");

        await Assert.That(async () => await this.FetchAsync(approve: false)).Throws<DeeplinkDeclinedException>();

        await Assert.That(string.Join(",", this.asked)).IsEqualTo("https://b.test");
        await Assert.That(string.Join(",", this.handler.Requests)).IsEqualTo(Start);
    }

    [Test]
    public async Task ApprovedServers_AreAskedAboutOnce()
    {
        this.handler[Start] = FakeHttpHandler.Redirect("https://b.test/1");
        this.handler["https://b.test/1"] = FakeHttpHandler.Redirect("https://a.test/2");
        this.handler["https://a.test/2"] = FakeHttpHandler.Redirect("https://b.test/3");
        this.handler["https://b.test/3"] = FakeHttpHandler.Content("data"u8.ToArray());

        await Assert.That(await this.FetchAsync()).IsEqualTo("data");
        await Assert.That(string.Join(",", this.asked)).IsEqualTo("https://b.test");
    }

    [Test]
    [Arguments("http://a.test/s.zip")]
    [Arguments("ftp://a.test/s.zip")]
    [Arguments("file://server/share/s.zip")]
    public async Task UnsafeRedirect_FailsWithoutAsking(string location)
    {
        this.handler[Start] = FakeHttpHandler.Redirect(location);

        await Assert.That(async () => await this.FetchAsync()).Throws<DeeplinkImportException>();

        await Assert.That(this.asked).IsEmpty();
        await Assert.That(this.handler.Requests).Count().IsEqualTo(1);
    }

    [Test]
    public async Task EndlessRedirect_Stops()
    {
        this.handler[Start] = FakeHttpHandler.Redirect(Start);

        await Assert.That(async () => await this.FetchAsync()).Throws<DeeplinkImportException>();

        await Assert.That(this.handler.Requests).Count().IsEqualTo(11);
    }

    private async Task<string> FetchAsync(bool approve = true)
    {
        var destination = Path.GetTempFileName();
        try
        {
            using var client = new HttpClient(this.handler, disposeHandler: false);
            await DeeplinkSourceFetcher.FetchToFileAsync(
                DeeplinkSource.TryParse(Start)!,
                destination,
                next =>
                {
                    this.asked.Add(next.Server!.ToString());
                    return Task.FromResult(approve);
                },
                progress: null,
                CancellationToken.None,
                client);
            return Encoding.UTF8.GetString(await File.ReadAllBytesAsync(destination));
        }
        finally
        {
            File.Delete(destination);
        }
    }
}
