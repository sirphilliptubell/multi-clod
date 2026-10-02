using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class UrlLinkRouterTests
{
    private static string Batch(string uri, string? project = null, string scheme = "multiclod") =>
        $"{scheme}://sessions/start/batch?uri={Uri.EscapeDataString(uri)}"
        + (project is null ? string.Empty : "&project=" + Uri.EscapeDataString(project));

    // --- scheme independence ---

    [Test]
    [Arguments("multi-clod")]
    [Arguments("multiclod")]
    public async Task Parse_StartBatch_WorksOnBothSchemes(string scheme)
    {
        var result = UrlLinkRouter.Parse(Batch("https://example.com/plan.xlsx", scheme: scheme));

        await Assert.That(result).IsEqualTo(new StartBatchLink("https://example.com/plan.xlsx", null));
    }

    [Test]
    [Arguments("multi-clod")]
    [Arguments("multiclod")]
    public async Task Parse_OpenSessionLog_WorksOnBothSchemes(string scheme)
    {
        var raw = $"{scheme}://open-session-log?url=" + Uri.EscapeDataString("https://example.com/session.zip");

        var result = UrlLinkRouter.Parse(raw);

        await Assert.That(result).IsEqualTo(new OpenSessionLogLink("https://example.com/session.zip"));
    }

    [Test]
    public async Task Parse_ForeignScheme_IsRejectedWithoutExample()
    {
        var result = UrlLinkRouter.Parse("https://open-session-log?url=x");

        await Assert.That(result).IsTypeOf<RejectedLink>();
        await Assert.That(((RejectedLink)result).ExampleUrl).IsNull();
    }

    [Test]
    public async Task Parse_NotAUri_IsRejected()
    {
        var result = UrlLinkRouter.Parse("not a uri at all");

        await Assert.That(result).IsTypeOf<RejectedLink>();
    }

    // --- unknown action ---

    [Test]
    public async Task Parse_UnknownAction_ListsSupportedActions()
    {
        var result = (RejectedLink)UrlLinkRouter.Parse("multiclod://do-something-else?url=x");

        await Assert.That(result.Reason).Contains("open-session-log");
        await Assert.That(result.Reason).Contains("sessions/start/batch");
        await Assert.That(result.ExampleUrl).IsNull();
    }

    // --- open-session-log (ported from the previous DeeplinkUri cases) ---

    [Test]
    public async Task Parse_OpenSessionLog_LocalPath_IsDecoded()
    {
        var raw = "multi-clod://open-session-log?url=" + Uri.EscapeDataString(@"C:\temp\session.zip");

        var result = UrlLinkRouter.Parse(raw);

        await Assert.That(result).IsEqualTo(new OpenSessionLogLink(@"C:\temp\session.zip"));
    }

    [Test]
    [Arguments("multi-clod://open-session-log?foo=bar")]
    [Arguments("multi-clod://open-session-log?url=")]
    [Arguments("multi-clod://open-session-log")]
    public async Task Parse_OpenSessionLog_MissingOrEmptyUrl_RejectedWithExample(string raw)
    {
        var result = (RejectedLink)UrlLinkRouter.Parse(raw);

        await Assert.That(result.Reason).Contains("url");
        await Assert.That(result.ExampleUrl).StartsWith("multiclod://open-session-log?url=");
    }

    // --- sessions/start/batch ---

    [Test]
    public async Task Parse_StartBatch_ProjectIsOptionalAndDecoded()
    {
        var result = UrlLinkRouter.Parse(Batch("https://example.com/plan.xlsx", "My Project"));

        await Assert.That(result).IsEqualTo(new StartBatchLink("https://example.com/plan.xlsx", "My Project"));
    }

    [Test]
    public async Task Parse_StartBatch_UnencodedSourceFromDocsExample_IsAccepted()
    {
        var result = UrlLinkRouter.Parse("multiclod://sessions/start/batch?uri=https://somewhere/something.xlsx");

        await Assert.That(result).IsEqualTo(new StartBatchLink("https://somewhere/something.xlsx", null));
    }

    [Test]
    [Arguments("multiclod://sessions/start/batch")]
    [Arguments("multiclod://sessions/start/batch?uri=")]
    [Arguments("multiclod://sessions/start/batch?project=Foo")]
    public async Task Parse_StartBatch_MissingUri_RejectedWithCopyableExample(string raw)
    {
        var result = (RejectedLink)UrlLinkRouter.Parse(raw);

        await Assert.That(result.Reason).Contains("uri");
        await Assert.That(result.ExampleUrl)
            .IsEqualTo("multiclod://sessions/start/batch?uri=https%3A%2F%2Fexample.com%2Fplan.xlsx&project=MyProject");
    }

    [Test]
    public async Task Parse_StartBatch_DuplicateUri_IsRejected()
    {
        var raw = "multiclod://sessions/start/batch?uri=https%3A%2F%2Fa%2Fa.xlsx&uri=https%3A%2F%2Fb%2Fb.xlsx";

        var result = (RejectedLink)UrlLinkRouter.Parse(raw);

        await Assert.That(result.Reason).Contains("more than once");
    }

    [Test]
    [Arguments("https://example.com/plan.csv")]
    [Arguments("https://example.com/plan")]
    [Arguments("https://example.com/plan.xlsx.zip")]
    [Arguments(@"C:\plans\plan.xls")]
    public async Task Parse_StartBatch_NonXlsxPath_RejectedWithExample(string uri)
    {
        var result = (RejectedLink)UrlLinkRouter.Parse(Batch(uri));

        await Assert.That(result.Reason).Contains(".xlsx");
        await Assert.That(result.ExampleUrl).IsNotNull();
    }

    [Test]
    [Arguments("https://example.com/plan.xlsx?sig=abc")]
    [Arguments("https://example.com/plan.xlsx#frag")]
    [Arguments("https://example.com/PLAN.XLSX")]
    public async Task Parse_StartBatch_XlsxPathIgnoresQueryAndCase(string uri)
    {
        var result = UrlLinkRouter.Parse(Batch(uri));

        await Assert.That(result).IsTypeOf<StartBatchLink>();
    }

    [Test]
    public async Task Parse_StartBatch_UncPath_IsAcceptedAsLocal()
    {
        var result = (StartBatchLink)UrlLinkRouter.Parse(Batch(@"\\server\share\plan.xlsx"));

        await Assert.That(result.Source).IsEqualTo(@"\\server\share\plan.xlsx");
        await Assert.That(result.SourceKind).IsEqualTo(UrlSourceKind.Local);
    }

    [Test]
    public async Task Parse_StartBatch_LocalPath_IsAcceptedAsLocal()
    {
        var result = (StartBatchLink)UrlLinkRouter.Parse(Batch(@"C:\plans\plan.xlsx"));

        await Assert.That(result.Source).IsEqualTo(@"C:\plans\plan.xlsx");
        await Assert.That(result.SourceKind).IsEqualTo(UrlSourceKind.Local);
    }

    [Test]
    public async Task Parse_StartBatch_FileUrl_IsNormalizedToPath()
    {
        var result = (StartBatchLink)UrlLinkRouter.Parse(Batch("file:///C:/plans/plan.xlsx"));

        await Assert.That(result.Source).IsEqualTo(@"C:\plans\plan.xlsx");
    }

    [Test]
    public async Task Parse_StartBatch_UnsupportedSourceScheme_IsRejected()
    {
        var result = (RejectedLink)UrlLinkRouter.Parse(Batch("ftp://example.com/plan.xlsx"));

        await Assert.That(result.Reason).Contains("ftp");
        await Assert.That(result.ExampleUrl).IsNotNull();
    }

    [Test]
    public async Task Parse_StartBatch_RelativeSource_IsRejected()
    {
        var result = UrlLinkRouter.Parse(Batch("plans/plan.xlsx"));

        await Assert.That(result).IsTypeOf<RejectedLink>();
    }

    // --- source warnings ---

    [Test]
    [Arguments("https://example.com/plan.xlsx", "Https", false)]
    [Arguments("http://example.com/plan.xlsx", "Http", true)]
    [Arguments(@"\\server\share\plan.xlsx", "Local", true)]
    public async Task SourceKind_DrivesWarning(string source, string kindName, bool hasWarning)
    {
        var kind = Enum.Parse<UrlSourceKind>(kindName);

        await Assert.That(UrlSourceKinds.Classify(source)).IsEqualTo(kind);
        await Assert.That(UrlSourceKinds.DescribeWarning(kind) is not null).IsEqualTo(hasWarning);
    }

    [Test]
    public async Task Actions_ExamplesRoundTripThroughTheRouter()
    {
        foreach (var action in UrlLinkRouter.Actions)
        {
            var result = UrlLinkRouter.Parse(action.ExampleUrl);

            await Assert.That(result).IsNotTypeOf<RejectedLink>();
        }
    }
}
