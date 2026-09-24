# tests/MultiClod.App.Tests/DeeplinkImportCoordinatorTests.cs

- DeeplinkImportCoordinatorTests · class · L9-L121 — public sealed class DeeplinkImportCoordinatorTests
- ImportAsync_LocalZipSource_ExtractsAndClassifies · method · L11-L35 — [Test]
- ImportAsync_SecondCallForSameDirectory_SkipsRefetchViaCompleteMarker · method · L37-L62 — [Test]
- ImportAsync_ZipWithNoRecognizableContent_ThrowsDeeplinkImportException · method · L64-L91 — [Test]
- WriteZip · method · L93-L102 — private static void WriteZip(string zipPath, IReadOnlyDictionary<string, string> entries)
- CreateScratchDirectory · method · L104-L109 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L111-L120 — private static void DeleteScratchDirectory(string path)
