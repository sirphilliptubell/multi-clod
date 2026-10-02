using System;
using System.Collections.Generic;
using MultiClod.App.BatchStart;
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
            var model = new BatchStartPlanningModel(new FakeRepositoryInspector(), new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: @"C:\should-not-be-used", useWorktrees: false);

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
            var model = new BatchStartPlanningModel(new FakeRepositoryInspector(), new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: scratchDir, useWorktrees: false);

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
        var model = new BatchStartPlanningModel(new FakeRepositoryInspector(), new FakeWorktreeManager());

        await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: false);

        await Assert.That(row.HasResolvedDirectory).IsFalse();
        await Assert.That(row.DirectoryExists).IsFalse();
    }

    [Test]
    public async Task RevalidateRow_DirectoryDoesNotExist_IsNotTreatedAsARepo()
    {
        var missingDir = @"C:\does-not-exist-" + Guid.NewGuid();
        var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", missingDir, "", ""));
        var repository = new FakeRepositoryInspector { RepoFolders = { missingDir } };
        var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

        await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: false);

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
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir } };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: false);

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
            var model = new BatchStartPlanningModel(new FakeRepositoryInspector(), new FakeWorktreeManager());

            await model.RevalidateAllAsync([existingRow, missingRow, unresolvedRow], defaultDirectory: "", useWorktrees: false);

            await Assert.That(model.CountMissingDirectories([existingRow, missingRow, unresolvedRow])).IsEqualTo(1);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task CountMissingDirectories_ExcludesAWorktreeDestinedRow()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var missingDir = @"C:\does-not-exist-" + Guid.NewGuid();
            var repoRow = new BatchStartRowViewModel(new BatchStartParsedRow("repo", "", scratchDir, "", ""));
            var plainMissingRow = new BatchStartRowViewModel(new BatchStartParsedRow("missing", "", missingDir, "", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir } };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateAllAsync([repoRow, plainMissingRow], defaultDirectory: "", useWorktrees: true);

            await Assert.That(repoRow.WillCreateWorktree).IsTrue();
            await Assert.That(model.CountMissingDirectories([repoRow, plainMissingRow])).IsEqualTo(1);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_WorktreesOff_NeverFlagsWillCreateWorktreeEvenInsideARepo()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir } };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: false);

            await Assert.That(row.IsGitRepo).IsTrue();
            await Assert.That(row.WillCreateWorktree).IsFalse();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_BlankFromBranch_ResolvesToPreselectedBranch()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main", "feature-a"], CurrentBranch = "feature-a" };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: true);

            await Assert.That(row.EffectiveFromBranch).IsEqualTo("feature-a");
            await Assert.That(row.EffectiveToBranch).IsEqualTo("feature-a");
            await Assert.That(row.FromBranchError).IsNull();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_NonExistentFromBranch_SetsFromBranchError()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "does-not-exist", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main"] };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: true);

            await Assert.That(row.FromBranchError).IsNotNull();
            await Assert.That(row.FromBranchError!).Contains("does-not-exist");
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_FromBranchErrorOnlyAppliesWhenAWorktreeWouldActuallyBeCreated()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "does-not-exist", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main"] };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: false);

            await Assert.That(row.FromBranchError).IsNull();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_BlankToBranch_ResolvesToEffectiveFromBranch()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "main", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main"] };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: true);

            await Assert.That(row.EffectiveToBranch).IsEqualTo("main");
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_ToBranchMatchingOnlyARemoteBranch_IsNotTreatedAsExistingLocally()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "main", "feature-remote-only"));
            var repository = new FakeRepositoryInspector
            {
                RepoFolders = { scratchDir },
                LocalBranches = ["main"],
                RemoteBranches = ["origin/feature-remote-only"],
            };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: true);

            await Assert.That(row.ToBranchExistsLocally).IsFalse();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task RevalidateRow_ToBranchMatchingALocalBranch_IsTreatedAsExistingLocally()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var row = new BatchStartRowViewModel(new BatchStartParsedRow("name", "", scratchDir, "main", "feature-a"));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main", "feature-a"] };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateRowAsync(row, defaultDirectory: "", useWorktrees: true);

            await Assert.That(row.ToBranchExistsLocally).IsTrue();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task GetInvalidFromBranchErrors_AggregatesAcrossAllRows()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var badRow1 = new BatchStartRowViewModel(new BatchStartParsedRow("first", "", scratchDir, "nope-1", ""));
            var badRow2 = new BatchStartRowViewModel(new BatchStartParsedRow("second", "", scratchDir, "nope-2", ""));
            var goodRow = new BatchStartRowViewModel(new BatchStartParsedRow("third", "", scratchDir, "main", ""));
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir }, LocalBranches = ["main"] };
            var model = new BatchStartPlanningModel(repository, new FakeWorktreeManager());

            await model.RevalidateAllAsync([badRow1, badRow2, goodRow], defaultDirectory: "", useWorktrees: true);

            await Assert.That(model.GetInvalidFromBranchErrors([badRow1, badRow2, goodRow]).Count).IsEqualTo(2);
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
}
