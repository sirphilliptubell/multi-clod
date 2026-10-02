# tests/MultiClod.App.Tests/SessionProvisioningServiceTests.cs

- SessionProvisioningServiceTests · class · L15-L261 — public sealed class SessionProvisioningServiceTests : IDisposable
- SessionProvisioningServiceTests · method · L21-L24 — public SessionProvisioningServiceTests()
- Dispose · method · L26-L29 — public void Dispose()
- LogPath · variable · L31-L31 — private string LogPath => Path.Combine(this.scratch, "log.txt");
- Create · method · L33-L33 — private SessionProvisioningService Create() => new(this.worktreeAdd.Object, this.submoduleUpdate.Object);
- NextOutcome · method · L36-L41 — private static Task<ProvisioningOutcome> NextOutcome(SessionProvisioningService service)
- WorktreeAddEmits · method · L43-L58 — private void WorktreeAddEmits(params string[] lines)
- Failed · method · L60-L60 — private static GitCommandFailedException Failed(string stderr = "fatal") => new(["x"], new CliResult(128, string.Empty, stderr));
- Start_WorktreeAddSucceeds_StreamsLinesToLogAndCompletesSucceeded · method · L62-L73 — [Test]
- Start_AddsNewBranchOffBaseAtTheGivenPath · method · L75-L98 — [Test]
- StartFromRef_ExistingLocalBranch_ChecksItOutWithoutNewBranch · method · L100-L120 — [Test]
- StartFromRef_NewBranch_CreatesItOffFromBranch · method · L122-L142 — [Test]
- Start_WorktreeAddFails_CompletesWorktreeAddFailedAndSkipsSubmodules · method · L144-L157 — [Test]
- Start_GitMissing_WritesTheNotFoundLineToTheLog · method · L159-L172 — [Test]
- Start_SubmoduleStepFails_CompletesSubmoduleCheckoutFailed · method · L174-L187 — [Test]
- Start_SubmoduleStep_StartsItsOwnFreshLog · method · L189-L211 — [Test]
- StartSubmoduleOnlyRetry_PassesRecursiveAndReportsOutcome · method · L213-L235 — [Test]
- Cancel_RunningJob_DoesNotRaiseCompleted · method · L237-L260 — [Test]
