# tests/MultiClod.App.Tests/SessionCostFileProcessorTests.cs

- SessionCostFileProcessorTests · class · L8-L251 — public sealed class SessionCostFileProcessorTests
- ProcessFile_FileDoesNotExist_ReturnsEmpty · method · L10-L24 — [Test]
- ProcessFile_NewFile_ComputesCostAndWritesSidecar · method · L26-L47 — [Test]
- ProcessFile_UnchangedMtime_TrustsSidecarWithoutReparsing · method · L49-L78 — [Test]
- ProcessFile_AppendedLine_IncrementallyAddsToExistingTotal · method · L80-L101 — [Test]
- ProcessFile_FileReplacedShorter_FullyReparsesFromScratch · method · L103-L126 — [Test]
- ProcessFile_TrulyUnknownModel_RecordsNullCost · method · L128-L146 — [Test]
- ProcessFile_PreviouslyUnknownModelNowKnown_SelfHealsWithFullReparse · method · L148-L177 — [Test]
- ProcessFile_MultipleModels_LastModelSlugIsTheMostRecentLine · method · L179-L198 — [Test]
- ProcessFile_UnchangedMtime_PreservesLastModelSlugFromSidecar · method · L200-L227 — [Test]
- AssistantLine · method · L229-L232 — private static string AssistantLine(string model, long inputTokens, long outputTokens) =>
- CreateScratchDirectory · method · L234-L239 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L241-L250 — private static void DeleteScratchDirectory(string path)
