using MultiClod.App.SessionLog.Tree;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class TreeSnapshotWatcherTests
{
    [Test]
    public async Task Watcher_KnownAgentFileGrows_RaisesChangesPending()
    {
        var sessionDirectory = CreateScratchDirectory();
        try
        {
            var mainFilePath = Path.Combine(sessionDirectory, $"{Guid.NewGuid()}.jsonl");
            File.WriteAllText(mainFilePath, "{}\n");

            var subagentsDirectory = Path.Combine(sessionDirectory, "subagents");
            Directory.CreateDirectory(subagentsDirectory);
            var agentFilePath = Path.Combine(subagentsDirectory, "agent-1.jsonl");
            File.WriteAllText(agentFilePath, "{}\n");

            var changesPending = new TaskCompletionSource();
            using var watcher = new TreeSnapshotWatcher(mainFilePath, sessionDirectory, [agentFilePath]);
            watcher.ChangesPending += () => changesPending.TrySetResult();

            // BeginWatching is deferred to a threadpool work item - give it a moment to actually
            // start watching before mutating the file, same margin SubagentTranscriptWatcherTests
            // relies on implicitly via its own "discovered" signal.
            await Task.Delay(300);
            File.AppendAllText(agentFilePath, "{}\n");

            await WaitOrTimeout(changesPending.Task);
        }
        finally
        {
            DeleteScratchDirectory(sessionDirectory);
        }
    }

    [Test]
    public async Task Watcher_NewAgentFileAppears_RaisesChangesPending()
    {
        var sessionDirectory = CreateScratchDirectory();
        try
        {
            var mainFilePath = Path.Combine(sessionDirectory, $"{Guid.NewGuid()}.jsonl");
            File.WriteAllText(mainFilePath, "{}\n");

            var subagentsDirectory = Path.Combine(sessionDirectory, "subagents");
            Directory.CreateDirectory(subagentsDirectory);

            var changesPending = new TaskCompletionSource();
            using var watcher = new TreeSnapshotWatcher(mainFilePath, sessionDirectory, []);
            watcher.ChangesPending += () => changesPending.TrySetResult();

            await Task.Delay(300);
            File.WriteAllText(Path.Combine(subagentsDirectory, "agent-2.jsonl"), "{}\n");

            await WaitOrTimeout(changesPending.Task);
        }
        finally
        {
            DeleteScratchDirectory(sessionDirectory);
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

    private static string CreateScratchDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static void DeleteScratchDirectory(string path)
    {
        try
        {
            Directory.Delete(path, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
