# tests/MultiClod.App.Tests/SkillDiscoveryServiceTests.cs

- SkillDiscoveryServiceTests · class · L8-L114 — public sealed class SkillDiscoveryServiceTests
- ScanPersonalSkills_RootDoesNotExist_ReturnsEmpty · method · L10-L26 — [Test]
- ScanPersonalSkills_ParsesFrontmatter_SortedByName · method · L28-L48 — [Test]
- ScanPersonalSkills_NoFrontmatter_FallsBackToFolderName · method · L50-L68 — [Test]
- ScanPersonalSkills_DirectoryWithoutSkillMd_IsSkipped · method · L70-L88 — [Test]
- WriteSkill · method · L90-L95 — private static void WriteSkill(string root, string folderName, string content)
- CreateScratchDirectory · method · L97-L102 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L104-L113 — private static void DeleteScratchDirectory(string path)
