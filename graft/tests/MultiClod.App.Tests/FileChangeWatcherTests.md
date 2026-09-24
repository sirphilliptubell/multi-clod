# tests/MultiClod.App.Tests/FileChangeWatcherTests.cs

- FileChangeWatcherTests · class · L8-L119 — public sealed class FileChangeWatcherTests
- Watcher_FileDoesNotExistYet_StartsInWaitingForFileState · method · L10-L28 — [Test]
- Watcher_FileCreatedAfterConstruction_TransitionsToWatching · method · L30-L58 — [Test]
- Watcher_FileWrittenToAfterWatching_RaisesChanged · method · L60-L93 — [Test]
- WaitOrTimeout · method · L95-L102 — private static async Task WaitOrTimeout(Task task, int timeoutMs = 5000)
- WaitUntil · method · L104-L118 — private static async Task WaitUntil(Func<bool> condition, int timeoutMs = 3000)
