# tests/MultiClod.App.Tests/ClaudeSettingsFileTests.cs

- ClaudeSettingsFileTests · class · L11-L133 — public sealed class ClaudeSettingsFileTests : IDisposable
- Dispose · method · L15-L26 — public void Dispose()
- SettingsPath · variable · L28-L28 — private string SettingsPath => Path.Combine(this.directory, "claude", "settings.json");
- Open · method · L30-L30 — private ClaudeSettingsFile Open() => new(this.SettingsPath);
- Seed · method · L32-L36 — private void Seed(string text)
- Edit_NoChangeOnMissingFile_CreatesNothing · method · L38-L46 — [Test]
- Edit_FirstChange_CreatesFolderAndFile · method · L48-L55 — [Test]
- Edit_PreservesUnrelatedKeysAndOrder_AndWritesNoBom · method · L57-L68 — [Test]
- Edit_LeavesNoTempFileBehind · method · L70-L79 — [Test]
- Edit_UnparsableFile_Throws_AndLeavesBytesUnchanged · method · L81-L90 — [Test]
- Edit_ReadOnlyFile_ThrowsIoException_AndLeavesContentUnchanged · method · L92-L102 — [Test]
- Edit_ReadsFreshEachTime_SoExternalChangesSurvive · method · L104-L116 — [Test]
- ReadText_MissingFile_IsEmpty · method · L118-L122 — [Test]
- ReadDocument_ErrorNamesTheFile · method · L124-L132 — [Test]
