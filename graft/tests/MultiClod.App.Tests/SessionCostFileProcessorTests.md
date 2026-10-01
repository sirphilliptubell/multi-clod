# tests/MultiClod.App.Tests/SessionCostFileProcessorTests.cs

- SessionCostFileProcessorTests · class · L8-L337 — public sealed class SessionCostFileProcessorTests
- ProcessFile_FileDoesNotExist_ReturnsEmpty · method · L10-L24 — [Test]
- ProcessFile_NewFile_ComputesCostAndWritesSidecar · method · L26-L47 — [Test]
- ProcessFile_UnchangedMtime_TrustsSidecarWithoutReparsing · method · L49-L79 — [Test]
- ProcessFile_AppendedLine_IncrementallyAddsToExistingTotal · method · L81-L102 — [Test]
- ProcessFile_FileReplacedShorter_FullyReparsesFromScratch · method · L104-L127 — [Test]
- ProcessFile_TrulyUnknownModel_RecordsNullCost · method · L129-L147 — [Test]
- ProcessFile_PreviouslyUnknownModelNowKnown_SelfHealsWithFullReparse · method · L149-L179 — [Test]
- ProcessFile_MultipleModels_LastModelSlugIsTheMostRecentLine · method · L181-L200 — [Test]
- ProcessFile_UnchangedMtime_PreservesLastModelSlugFromSidecar · method · L202-L230 — [Test]
- ProcessFile_SameMessageIdOnConsecutiveLines_OnlyCountsCostOnce · method · L232-L253 — [Test]
- ProcessFile_SameMessageIdAcrossIncrementalReads_StillOnlyCountsCostOnce · method · L255-L279 — [Test]
- ProcessFile_SidecarPredatesDedup_FullyReparsesToCorrectDoubledTotal · method · L281-L311 — [Test]
- AssistantLine · method · L313-L318 — private static string AssistantLine(string model, long inputTokens, long outputTokens, string? messageId = null) =>
- CreateScratchDirectory · method · L320-L325 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L327-L336 — private static void DeleteScratchDirectory(string path)
