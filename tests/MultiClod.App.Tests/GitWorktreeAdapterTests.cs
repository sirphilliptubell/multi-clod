using MultiClod.App.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class GitWorktreeAdapterTests
{
    [Test]
    public async Task ComputeWorktreePath_NoRootFolder_UsesSiblingWorktreesFolder()
    {
        var path = GitWorktreeAdapter.ComputeWorktreePath("C:\\git\\multi-clod", "fix-login", "multi-clod", worktreeRootFolder: null);

        await Assert.That(path).IsEqualTo("C:\\git\\multi-clod.worktrees\\fix-login");
    }

    [Test]
    public async Task ComputeWorktreePath_WithRootFolder_UsesRepoNameDotWorktreeName()
    {
        var path = GitWorktreeAdapter.ComputeWorktreePath("C:\\git\\my-repo", "stuff", "my-repo", worktreeRootFolder: "C:\\wt");

        await Assert.That(path).IsEqualTo("C:\\wt\\my-repo.stuff");
    }
}
