# tests/MultiClod.App.Tests/SafeZipExtractorTests.cs

- SafeZipExtractorTests · class · L9-L126 — public sealed class SafeZipExtractorTests
- Extract_ValidZipWithNestedFolders_ExtractsAllEntries · method · L11-L36 — [Test]
- Extract_ZipSlipEntry_ThrowsAndLeavesDestinationClean · method · L38-L69 — [Test]
- Extract_CorruptZip_ThrowsDeeplinkImportException · method · L71-L96 — [Test]
- WriteZip · method · L98-L107 — private static void WriteZip(string zipPath, IReadOnlyDictionary<string, string> entries)
- CreateScratchDirectory · method · L109-L114 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L116-L125 — private static void DeleteScratchDirectory(string path)
