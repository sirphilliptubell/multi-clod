# tests/MultiClod.App.Tests/OutputStyleDiscoveryServiceTests.cs

- OutputStyleDiscoveryServiceTests · class · L8-L113 — public sealed class OutputStyleDiscoveryServiceTests
- ScanPersonalOutputStyles_RootDoesNotExist_ReturnsEmpty · method · L10-L26 — [Test]
- ScanPersonalOutputStyles_ParsesFrontmatter_SortedByName · method · L28-L48 — [Test]
- ScanPersonalOutputStyles_NoFrontmatter_FallsBackToFileName · method · L50-L68 — [Test]
- ScanPersonalOutputStyles_NonMdFile_IsSkipped · method · L70-L88 — [Test]
- WriteOutputStyle · method · L90-L94 — private static void WriteOutputStyle(string root, string fileName, string content)
- CreateScratchDirectory · method · L96-L101 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L103-L112 — private static void DeleteScratchDirectory(string path)
