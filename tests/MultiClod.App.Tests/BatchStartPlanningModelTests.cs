using System;
using System.Collections.Generic;
using System.Threading;
using MultiClod.App.BatchStart;
using MultiClod.App.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class BatchStartPlanningModelTests
{
    [Test]
    public async Task RevalidateRow_ExplicitDirectory_WinsOverDefault()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "", ""));
            var model = new BatchStartPlanningModel(new FakeGitRepository());

            model.RevalidateRow(row, defaultDirectory: @"C:\should-not-be-used");

            await Assert.That(row.ResolvedDirectory).IsEqualTo(scratchDir);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_BlankDirectory_FallsBackToDefault()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", "", "", ""));
            var model = new BatchStartPlanningModel(new FakeGitRepository());

            model.RevalidateRow(row, defaultDirectory: scratchDir);

            await Assert.That(row.ResolvedDirectory).IsEqualTo(scratchDir);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_BlankDirectoryAndNoDefault_HasNoResolvedDirectory()
    {
        var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", "", "", ""));
        var model = new BatchStartPlanningModel(new FakeGitRepository());

        model.RevalidateRow(row, defaultDirectory: "");

        await Assert.That(row.HasResolvedDirectory).IsFalse();
        await Assert.That(row.DirectoryExists).IsFalse();
    }

    [Test]
    public async Task RevalidateRow_DirectoryDoesNotExist_IsNotTreatedAsARepo()
    {
        var missingDir = @"C:\does-not-exist-" + Guid.NewGuid();
        var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", missingDir, "", ""));
        var repository = new FakeGitRepository { RepoFolders = { missingDir } };
        var model = new BatchStartPlanningModel(repository);

        model.RevalidateRow(row, defaultDirectory: "");

        await Assert.That(row.DirectoryExists).IsFalse();
        await Assert.That(row.IsGitRepo).IsFalse();
    }

    [Test]
    public async Task RevalidateRow_ExistingDirectoryInsideRepo_IsFlaggedAsRepo()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "", ""));
            var repository = new FakeGitRepository { RepoFolders = { scratchDir } };
            var model = new BatchStartPlanningModel(repository);

            model.RevalidateRow(row, defaultDirectory: "");

            await Assert.That(row.IsGitRepo).IsTrue();
            await Assert.That(row.RepoRoot).IsEqualTo(scratchDir);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task CountMissingDirectories_CountsOnlyRowsWithAResolvedButNonExistentDirectory()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var existingRow = new BatchStartRowViewModel(new BatchStartParsedRow("exists", "", scratchDir, "", ""));
            var missingRow = new BatchStartRowViewModel(new BatchStartParsedRow("missing", "", @"C:\does-not-exist-" + Guid.NewGuid(), "", ""));
            var unresolvedRow = new BatchStartRowViewModel(new BatchStartParsedRow("unresolved", "", "", "", ""));
            var model = new BatchStartPlanningModel(new FakeGitRepository());

            model.RevalidateAll([existingRow, missingRow, unresolvedRow], defaultDirectory: "");

            await Assert.That(model.CountMissingDirectories([existingRow, missingRow, unresolvedRow])).IsEqualTo(1);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    private static string CreateScratchDirectory()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        System.IO.Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteScratchDirectory(string path)
    {
        try
        {
            System.IO.Directory.Delete(path, recursive: true);
        }
        catch (System.IO.IOException)
        {
        }
    }

    private sealed class FakeGitRepository : IGitRepository
    {
        public HashSet<string> RepoFolders { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool TryGetRepoRoot(string folder, out string repoRoot)
        {
            repoRoot = this.RepoFolders.Contains(folder) ? folder : string.Empty;
            return this.RepoFolders.Contains(folder);
        }

        public IReadOnlyList<string> GetLocalBranches(string repoRoot) => [];

        public IReadOnlyList<string> GetRemoteBranches(string repoRoot) => [];

        public string? GetDefaultRemoteBranch(string repoRoot) => null;

        public string? GetCurrentBranch(string repoRoot) => null;

        public bool IsLinkedWorktree(string folder) => false;

        public string? GetMainRepoRoot(string folder) => null;

        public WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken) => new(
            IsDirty: false,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: []);

        public string GetRepositoryName(string folder) => string.Empty;

        public int GetTopLevelSubmoduleCount(string folder) => 0;
    }
}
