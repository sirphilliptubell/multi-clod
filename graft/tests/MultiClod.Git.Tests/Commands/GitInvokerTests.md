# tests/MultiClod.Git.Tests/Commands/GitInvokerTests.cs

- GitInvokerTests · class · L9-L71 — public sealed class GitInvokerTests
- RunAsync_ZeroExit_ReturnsResult · method · L11-L22 — [Test]
- RunAsync_NonZeroExit_ThrowsWithExitCodeAndStandardError · method · L24-L35 — [Test]
- RunAsync_WithCallback_UsesStreamingOverloadAndForwardsLines · method · L37-L47 — [Test]
- RunAsync_StreamingFailure_StillCarriesCollectedStandardError · method · L49-L58 — [Test]
- SplitLines_TrimsEntriesAndDropsBlanks · method · L60-L64 — [Test]
- SplitLines_WithoutTrim_KeepsLeadingCharacterAndStripsCarriageReturn · method · L66-L70 — [Test]
