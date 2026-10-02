using System.IO;
using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class UrlProtocolsDocsTests
{
    // Every example in a "url" fenced block of docs/url-protocols.md is a link the app must accept,
    // so the doc cannot drift from the router.
    [Test]
    public async Task Docs_UrlExamples_AreAcceptedByTheRouter()
    {
        var docPath = FindDoc();
        var examples = ReadUrlFenceLines(File.ReadAllLines(docPath));

        await Assert.That(examples).IsNotEmpty();
        foreach (var example in examples)
        {
            await Assert.That(UrlLinkRouter.Parse(example)).IsNotTypeOf<RejectedLink>();
        }
    }

    [Test]
    public async Task Docs_MentionEveryRoutedAction()
    {
        var text = File.ReadAllText(FindDoc());

        foreach (var action in UrlLinkRouter.Actions)
        {
            await Assert.That(text).Contains(action.Route);
        }
    }

    private static List<string> ReadUrlFenceLines(IEnumerable<string> lines)
    {
        var result = new List<string>();
        var inUrlFence = false;
        foreach (var line in lines)
        {
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                inUrlFence = !inUrlFence && line.Trim() == "```url";
                continue;
            }

            if (inUrlFence && line.Trim().Length > 0)
            {
                result.Add(line.Trim());
            }
        }

        return result;
    }

    private static string FindDoc()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "docs", "url-protocols.md");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException("docs/url-protocols.md was not found above the test output directory.");
    }
}
