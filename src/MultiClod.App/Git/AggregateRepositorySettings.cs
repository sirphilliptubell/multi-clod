using System.Collections.Generic;

namespace MultiClod.App.Git;

/// <summary>
/// The slice of AppSettings that decides Aggregate Repository membership (see LEXICON.md) - built
/// once by MainWindow per delete-worktree check and passed into
/// <see cref="WorktreeRemovalModel.IsAggregateRepository"/>, rather than threading three primitives
/// through every call site.
/// </summary>
internal readonly record struct AggregateRepositorySettings(bool Enabled, int MinimumSubmoduleCount, IReadOnlyList<string> Patterns);
