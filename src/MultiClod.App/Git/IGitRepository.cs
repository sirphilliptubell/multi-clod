using System.Collections.Generic;

namespace MultiClod.App.Git;

/// <summary>
/// Read-only git queries against a working folder. Seam over <see cref="GitRepositoryAdapter"/>
/// (a real git.exe process) so <see cref="WorktreeSectionModel"/> can be tested against a fake
/// instead of a real checkout.
/// </summary>
internal interface IGitRepository
{
    bool TryGetRepoRoot(string folder, out string repoRoot);

    IReadOnlyList<string> GetLocalBranches(string repoRoot);

    IReadOnlyList<string> GetRemoteBranches(string repoRoot);

    string? GetDefaultRemoteBranch(string repoRoot);

    string? GetCurrentBranch(string repoRoot);
}
