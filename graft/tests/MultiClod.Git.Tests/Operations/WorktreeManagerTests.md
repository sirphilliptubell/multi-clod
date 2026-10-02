# tests/MultiClod.Git.Tests/Operations/WorktreeManagerTests.cs

- WorktreeManagerTests · class · L11-L231 — public sealed class WorktreeManagerTests : IDisposable
- WorktreeManagerTests · method · L18-L21 — public WorktreeManagerTests()
- Dispose · method · L23-L26 — public void Dispose()
- Create · method · L28-L28 — private WorktreeManager Create() => new(this.worktreeAdd.Object, this.worktreeRemove.Object, this.submoduleUpdate.Object);
- Failed · method · L30-L31 — private static GitCommandFailedException Failed(string stderr) =>
- ComputeWorktreePath_NoCentralRoot_UsesSiblingWorktreesFolder · method · L35-L41 — [Test]
- ComputeWorktreePath_TrailingSeparatorOnRepoRoot_IsIgnored · method · L43-L49 — [Test]
- ComputeWorktreePath_CentralRoot_PrefixesRepositoryName · method · L51-L57 — [Test]
- Create_Success_AddsNewBranchOffBaseAtComputedPath_AndCreatesParentFolder · method · L61-L89 — [Test]
- Create_BranchAlreadyExists_ReturnsGitsMessageVerbatimAndNoPath · method · L91-L103 — [Test]
- Create_GitPrintedNothing_UsesGenericMessage · method · L105-L115 — [Test]
- Create_GitMissing_ReturnsFailureNotAnException · method · L117-L128 — [Test]
- Create_ParentFolderCannotBeCreated_NamesTheFolderAndNeverRunsGit · method · L130-L144 — [Test]
- Create_Cancellation_Propagates · method · L146-L155 — [Test]
- Remove_IsAlwaysForced · method · L159-L176 — [Test]
- Remove_Failure_CarriesGitsMessage_OrGenericWhenSilent · method · L178-L192 — [Test]
- CheckoutSubmodules_PassesRecursiveAndCallback · method · L196-L217 — [Test]
- CheckoutSubmodules_Failure_ReturnsGitsMessage · method · L219-L230 — [Test]
