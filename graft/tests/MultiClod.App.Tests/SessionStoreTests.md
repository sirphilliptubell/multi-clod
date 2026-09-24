# tests/MultiClod.App.Tests/SessionStoreTests.cs

- SessionStoreTests · class · L8-L211 — public sealed class SessionStoreTests
- RoundTrip_SaveThenLoad_ReturnsSameData · method · L10-L33 — [Test]
- RoundTrip_SaveThenLoad_PersistsLastActivity · method · L35-L56 — [Test]
- Load_NoFileYet_ReturnsEmptyFile · method · L58-L74 — [Test]
- Load_CorruptPrimary_FallsBackToNewestBackup · method · L76-L105 — [Test]
- Load_CorruptPrimaryAndNoBackups_ReturnsEmptyFile · method · L107-L128 — [Test]
- RepeatedSaves_CapBackupsAtTen_AndNeverDropAWrite · method · L130-L164 — [Test]
- SampleFile · method · L166-L192 — private static SessionsFile SampleFile()
- CreateScratchDirectory · method · L194-L199 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L201-L210 — private static void DeleteScratchDirectory(string path)
