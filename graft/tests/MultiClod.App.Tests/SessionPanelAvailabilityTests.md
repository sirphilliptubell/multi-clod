# tests/MultiClod.App.Tests/SessionPanelAvailabilityTests.cs

- SessionPanelAvailabilityTests · class · L8-L204 — public sealed class SessionPanelAvailabilityTests
- HasAnyMemoryFile_DirectoryDoesNotExist_ReturnsFalse · method · L10-L24 — [Test]
- HasAnyMemoryFile_DirectoryExistsButEmpty_ReturnsFalse · method · L26-L40 — [Test]
- HasAnyMemoryFile_ContainsMdFile_ReturnsTrue · method · L42-L58 — [Test]
- HasContextOrSkills_NeitherClaudeMdNorSkills_ReturnsFalse · method · L60-L74 — [Test]
- HasContextOrSkills_HasClaudeMd_ReturnsTrue · method · L76-L92 — [Test]
- HasContextOrSkills_HasSkillWithoutClaudeMd_ReturnsTrue · method · L94-L112 — [Test]
- HasContextOrSkills_SkillFolderWithoutSkillMd_ReturnsFalse · method · L114-L130 — [Test]
- HasAnyOutputStyle_DirectoryDoesNotExist_ReturnsFalse · method · L132-L146 — [Test]
- HasAnyOutputStyle_HasMdFile_ReturnsTrue · method · L148-L166 — [Test]
- HasAnyOutputStyle_DirectoryExistsButEmpty_ReturnsFalse · method · L168-L185 — [Test]
- CreateScratchDirectory · method · L187-L192 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L194-L203 — private static void DeleteScratchDirectory(string path)
