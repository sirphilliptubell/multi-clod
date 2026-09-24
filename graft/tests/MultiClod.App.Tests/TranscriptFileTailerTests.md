# tests/MultiClod.App.Tests/TranscriptFileTailerTests.cs

- TranscriptFileTailerTests · class · L8-L246 — public sealed class TranscriptFileTailerTests
- Tailer_FileAlreadyExists_ReadsExistingLinesImmediately · method · L10-L45 — [Test]
- Tailer_AppendedLineAfterInitialRead_IsEmittedExactlyOnce · method · L47-L89 — [Test]
- Tailer_TornLineMidWrite_IsNotEmittedUntilNewlineArrives · method · L91-L149 — [Test]
- Tailer_FileDoesNotExistYet_StartsInWaitingForFileState · method · L151-L172 — [Test]
- Tailer_FileCreatedAfterConstruction_TransitionsToTailing · method · L174-L202 — [Test]
- WaitOrTimeout · method · L204-L211 — private static async Task WaitOrTimeout(Task task, int timeoutMs = 5000)
- WaitUntil · method · L213-L227 — private static async Task WaitUntil(Func<bool> condition, int timeoutMs = 3000)
- CreateScratchFile · method · L229-L234 — private static string CreateScratchFile()
- DeleteScratchFile · method · L236-L245 — private static void DeleteScratchFile(string path)
