# tests/MultiClod.App.Tests/OutputStyleFileNameValidatorTests.cs

- OutputStyleFileNameValidatorTests · class · L8-L99 — public sealed class OutputStyleFileNameValidatorTests
- Sanitize_StripsWindowsIllegalCharacters · method · L10-L16 — [Test]
- Sanitize_PreservesSpacesAndMixedCase · method · L21-L27 — [Test]
- Sanitize_TrimsTrailingDotsAndSpaces · method · L29-L35 — [Test]
- TryValidate_EmptyName_ReturnsFalseWithError · method · L37-L44 — [Test]
- TryValidate_UniqueName_ReturnsTrue · method · L46-L61 — [Test]
- TryValidate_NameAlreadyUsed_ReturnsFalseWithError · method · L63-L80 — [Test]
- CreateScratchDirectory · method · L82-L87 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L89-L98 — private static void DeleteScratchDirectory(string path)
