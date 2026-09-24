# tests/MultiClod.App.Tests/SessionTreeControllerProvisioningTests.cs

- SessionTreeControllerProvisioningTests · class · L10-L158 — public sealed class SessionTreeControllerProvisioningTests
- AddProvisioningSession_AddsInProgressNodeToTree · method · L12-L24 — [Test]
- MarkProvisioningSucceeded_ClearsStateAndLogPath_AndSetsDoneActivity · method · L26-L39 — [Test]
- MarkProvisioningFailed_WorktreeCreated_BecomesNonBlockingWarning · method · L41-L58 — [Test]
- MarkProvisioningFailed_WorktreeNotCreated_FallsThroughToWorkingDirectoryMissing · method · L60-L74 — [Test]
- Load_SessionStillInProgress_NormalizesBasedOnWhetherDirectoryExists · method · L76-L139 — [Test]
- CreateScratchDirectory · method · L141-L146 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L148-L157 — private static void DeleteScratchDirectory(string path)
