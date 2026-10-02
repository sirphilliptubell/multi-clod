using MultiClod.App.Context;
using MultiClod.App.SessionScope;
using MultiClod.App.Validation;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionScopedPathsTests
{
    [Test]
    public async Task GetMemoryDirectory_MatchesClaudeProjectPathEncodingUnderClaudeConfigRoot()
    {
        var workingDirectory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        var expected = Path.Combine(ClaudeConfigDirectory.Root, "projects", ClaudeProjectPath.Encode(workingDirectory), "memory");

        var actual = SessionScopedPaths.GetMemoryDirectory(workingDirectory);

        await Assert.That(actual).IsEqualTo(expected);
    }
}
