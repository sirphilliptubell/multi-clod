# tests/MultiClod.App.Tests/SessionCostFileProcessorTests.cs

- SessionCostFileProcessorTests · class · L8-L201 — public sealed class SessionCostFileProcessorTests
- ProcessFile_FileDoesNotExist_ReturnsEmpty · method · L10-L24 — [Test]
- ProcessFile_NewFile_ComputesCostAndWritesSidecar · method · L26-L47 — [Test]
- ProcessFile_UnchangedMtime_TrustsSidecarWithoutReparsing · method · L49-L78 — [Test]
- ProcessFile_AppendedLine_IncrementallyAddsToExistingTotal · method · L80-L101 — [Test]
- ProcessFile_FileReplacedShorter_FullyReparsesFromScratch · method · L103-L126 — [Test]
- ProcessFile_TrulyUnknownModel_RecordsNullCost · method · L128-L146 — [Test]
- ProcessFile_PreviouslyUnknownModelNowKnown_SelfHealsWithFullReparse · method · L148-L177 — [Test]
- AssistantLine · method · L179-L182 — private static string AssistantLine(string model, long inputTokens, long outputTokens) =>
- CreateScratchDirectory · method · L184-L189 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L191-L200 — private static void DeleteScratchDirectory(string path)
