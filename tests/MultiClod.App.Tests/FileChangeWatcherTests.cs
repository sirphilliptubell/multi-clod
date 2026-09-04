using MultiClod.App.SessionLog;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class FileChangeWatcherTests
{
    [Test]
    public async Task Watcher_FileDoesNotExistYet_StartsInWaitingForFileState()
    {
        var directory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "session.jsonl");

        try
        {
            using var watcher = new FileChangeWatcher(path);

            await WaitUntil(() => watcher.State == FileWatchState.WaitingForFile);
            await Assert.That(watcher.State).IsEqualTo(FileWatchState.WaitingForFile);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task Watcher_FileCreatedAfterConstruction_TransitionsToWatching()
    {
        var directory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "session.jsonl");

        try
        {
            using var watcher = new FileChangeWatcher(path);
            var becameWatching = new TaskCompletionSource();
            watcher.StateChanged += state =>
            {
                if (state == FileWatchState.Watching)
                {
                    becameWatching.TrySetResult();
                }
            };

            File.WriteAllText(path, "hello\n");

            await WaitOrTimeout(becameWatching.Task);
            await Assert.That(watcher.State).IsEqualTo(FileWatchState.Watching);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task Watcher_FileWrittenToAfterWatching_RaisesChanged()
    {
        var directory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "session.jsonl");
        File.WriteAllText(path, "line one\n");

        try
        {
            using var watcher = new FileChangeWatcher(path);
            var becameWatching = new TaskCompletionSource();
            watcher.StateChanged += state =>
            {
                if (state == FileWatchState.Watching)
                {
                    becameWatching.TrySetResult();
                }
            };

            await WaitOrTimeout(becameWatching.Task);

            var changed = new TaskCompletionSource();
            watcher.Changed += () => changed.TrySetResult();

            File.AppendAllText(path, "line two\n");

            await WaitOrTimeout(changed.Task);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static async Task WaitOrTimeout(Task task, int timeoutMs = 5000)
    {
        var completed = await Task.WhenAny(task, Task.Delay(timeoutMs));
        if (completed != task)
        {
            throw new TimeoutException("Timed out waiting for the watcher event.");
        }
    }

    private static async Task WaitUntil(Func<bool> condition, int timeoutMs = 3000)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            if (condition())
            {
                return;
            }

            await Task.Delay(50);
        }

        throw new TimeoutException("Condition was not met in time.");
    }
}
