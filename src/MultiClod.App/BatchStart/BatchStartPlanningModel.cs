using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MultiClod.App.Git;

namespace MultiClod.App.BatchStart;

/// <summary>
/// The decision logic behind the Batch Start grid - resolves each row's effective directory and
/// whether it's a git repo, mirroring WorktreeSectionModel's role for AddSessionDialog but across
/// many rows at once. Caches repo detection by resolved directory so an N-row batch sharing one
/// default directory only shells out to git once, not once per row.
/// </summary>
internal sealed class BatchStartPlanningModel(IGitRepository repository)
{
    private readonly Dictionary<string, (bool IsRepo, string? RepoRoot)> repoDetectionCache = new(StringComparer.OrdinalIgnoreCase);

    internal void RevalidateRow(BatchStartRowViewModel row, string defaultDirectory)
    {
        var resolvedDirectory = row.Directory.Length > 0 ? row.Directory : defaultDirectory;
        row.ResolvedDirectory = resolvedDirectory;
        row.DirectoryExists = resolvedDirectory.Length > 0 && Directory.Exists(resolvedDirectory);

        if (!row.DirectoryExists)
        {
            row.IsGitRepo = false;
            row.RepoRoot = null;
            return;
        }

        if (!this.repoDetectionCache.TryGetValue(resolvedDirectory, out var cached))
        {
            var isRepo = repository.TryGetRepoRoot(resolvedDirectory, out var repoRoot);
            cached = (isRepo, isRepo ? repoRoot : null);
            this.repoDetectionCache[resolvedDirectory] = cached;
        }

        row.IsGitRepo = cached.IsRepo;
        row.RepoRoot = cached.RepoRoot;
    }

    internal void RevalidateAll(IEnumerable<BatchStartRowViewModel> rows, string defaultDirectory)
    {
        this.repoDetectionCache.Clear();
        foreach (var row in rows)
        {
            this.RevalidateRow(row, defaultDirectory);
        }
    }

    /// <summary>
    /// Rows whose resolved directory is non-empty but doesn't exist on disk yet - what "Create {x}
    /// directories" counts/creates. A row with no resolved directory at all (blank cell, no
    /// default set) is a stronger error the checkbox can't fix, so it's excluded here.
    /// </summary>
    internal int CountMissingDirectories(IEnumerable<BatchStartRowViewModel> rows) =>
        rows.Count(row => row.HasResolvedDirectory && !row.DirectoryExists);
}
