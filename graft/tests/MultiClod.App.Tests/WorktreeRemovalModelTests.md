# tests/MultiClod.App.Tests/WorktreeRemovalModelTests.cs

- WorktreeRemovalModelTests · class · L10-L211 — public sealed class WorktreeRemovalModelTests
- IsWorktree_DelegatesToRepository · method · L12-L19 — [Test]
- GetStatus_ReportsDirtySubmodules · method · L21-L39 — [Test]
- IsClean_NonAggregateRepository_UsesRawIsDirty · method · L41-L55 — [Test]
- IsClean_AggregateRepository_IgnoresSubmoduleRefOnlyDirtiness · method · L57-L69 — [Test]
- IsClean_OwnUnpushedCommits_AlwaysBlocksRegardlessOfAggregateRepository · method · L71-L84 — [Test]
- IsClean_UnpushedSubmodules_AlwaysBlocksRegardlessOfAggregateRepository · method · L86-L99 — [Test]
- IsClean_DirtySubmodules_AlwaysBlocksRegardlessOfAggregateRepository · method · L101-L114 — [Test]
- IsAggregateRepository_DisabledSetting_AlwaysFalse · method · L116-L125 — [Test]
- IsAggregateRepository_BelowMinimumSubmoduleCount_False · method · L127-L136 — [Test]
- IsAggregateRepository_NameDoesNotMatchPattern_False · method · L138-L147 — [Test]
- IsAggregateRepository_MeetsCountAndPattern_True · method · L149-L158 — [Test]
- IsAggregateRepository_ZeroMinimumSubmoduleCount_MatchesOnPatternAlone · method · L160-L169 — [Test]
- Remove_ResolvesMainRepoRootBeforeCallingWorktree · method · L171-L183 — [Test]
- Remove_Failure_PassesThroughError · method · L185-L196 — [Test]
- Remove_NoMainRepoRoot_FailsWithoutCallingWorktree · method · L198-L210 — [Test]
