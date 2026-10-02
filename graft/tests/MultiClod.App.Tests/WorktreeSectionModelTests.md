# tests/MultiClod.App.Tests/WorktreeSectionModelTests.cs

- WorktreeSectionModelTests · class · L9-L158 — public sealed class WorktreeSectionModelTests
- GetBranchOptions_PinsLocalFormOfDefaultBranch · method · L11-L26 — [Test]
- GetBranchOptions_PinsRemoteFormWhenNoLocalBranchExists · method · L28-L42 — [Test]
- GetBranchOptions_DoesNotDuplicateARemoteBranchAlreadyTrackedLocally · method · L44-L58 — [Test]
- GetBranchOptions_SortsRemainingBranchesCaseInsensitively · method · L60-L74 — [Test]
- GetBranchOptions_PreselectsCurrentBranchWhenPresent · method · L76-L90 — [Test]
- GetBranchOptions_NoPreselectionWhenHeadIsDetached · method · L92-L106 — [Test]
- TryDetectRepo_NotARepo_ReturnsNull · method · L108-L116 — [Test]
- CreateWorktree_Success_PassesThroughWorktreePath · method · L118-L129 — [Test]
- CreateWorktree_Failure_PassesThroughError · method · L131-L142 — [Test]
- CreateWorktree_PassesRepositoryNameAndRootFolderThrough · method · L144-L157 — [Test]
