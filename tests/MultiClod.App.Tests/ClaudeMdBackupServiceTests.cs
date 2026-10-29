using MultiClod.App.Context;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeMdBackupServiceTests
{
    private static readonly DateTime FixedNow = new(2026, 10, 28, 15, 30, 12, DateTimeKind.Utc);

    [Test]
    public async Task Scan_FirstBackup_WritesUtcTimestampedCopy()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "hello");

        using var service = scratch.CreateService(claudeMd, () => FixedNow);
        service.Scan();

        var expected = Path.Combine(scratch.BackupRoot, "claude.20261028T153012Z.md");
        await Assert.That(File.Exists(expected)).IsTrue();
        await Assert.That(File.ReadAllText(expected)).IsEqualTo("hello");
    }

    [Test]
    public async Task Scan_IdenticalContent_DoesNotWriteAnotherBackup()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "hello");
        var clock = scratch.TickingClock();

        using var service = scratch.CreateService(claudeMd, clock);
        service.Scan();
        service.Scan();

        // A fresh instance models an app restart with no edits in between.
        using var restarted = scratch.CreateService(claudeMd, clock);
        restarted.Scan();

        await Assert.That(scratch.RootBackups()).Count().IsEqualTo(1);
    }

    [Test]
    public async Task Scan_ChangedContent_WritesNewBackupAndKeepsOldOne()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");
        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());

        service.Scan();
        File.WriteAllText(claudeMd, "two");
        service.Scan();

        var contents = scratch.RootBackups().Select(File.ReadAllText).ToList();
        await Assert.That(contents).IsEquivalentTo(new[] { "one", "two" });
    }

    [Test]
    public async Task Scan_RevertToEarlierContent_IsBackedUpAgain()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");
        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());

        service.Scan();
        File.WriteAllText(claudeMd, "two");
        service.Scan();
        File.WriteAllText(claudeMd, "one");
        service.Scan();

        await Assert.That(scratch.RootBackups()).Count().IsEqualTo(3);
    }

    [Test]
    public async Task Scan_EmptyFile_IsBackedUpAndEarlierBackupsSurvive()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "precious");
        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());

        service.Scan();
        File.WriteAllText(claudeMd, string.Empty);
        service.Scan();

        var contents = scratch.RootBackups().Select(File.ReadAllText).ToList();
        await Assert.That(contents).IsEquivalentTo(new[] { "precious", string.Empty });
    }

    [Test]
    public async Task Scan_MissingFile_WritesNothingAndKeepsEarlierBackups()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "keep me");
        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());

        service.Scan();
        File.Delete(claudeMd);
        service.Scan();

        await Assert.That(scratch.RootBackups()).Count().IsEqualTo(1);
    }

    [Test]
    public async Task Scan_NeverExistedFile_WritesNothingAndDoesNotThrow()
    {
        using var scratch = new Scratch();
        using var service = scratch.CreateService(Path.Combine(scratch.ClaudeDir, "CLAUDE.md"), scratch.TickingClock());

        service.Scan();

        await Assert.That(scratch.RootBackups()).IsEmpty();
    }

    [Test]
    public async Task Scan_SameSecondDifferentContent_DoesNotOverwrite()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");
        using var service = scratch.CreateService(claudeMd, () => FixedNow);

        service.Scan();
        File.WriteAllText(claudeMd, "two");
        service.Scan();
        File.WriteAllText(claudeMd, "three");
        service.Scan();
        // Identical to the newest ("three", suffix -3) even though it was written under the same
        // second as unsuffixed "one" - proves the newest-lookup orders suffixed names after it.
        service.Scan();

        var contents = scratch.RootBackups().Select(File.ReadAllText).ToList();
        await Assert.That(contents).IsEquivalentTo(new[] { "one", "two", "three" });
    }

    [Test]
    public async Task Scan_Import_IsBackedUpInItsOwnSubfolder()
    {
        using var scratch = new Scratch();
        scratch.WriteClaude("rules.md", "rule text");
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "@rules.md");

        using var service = scratch.CreateService(claudeMd, () => FixedNow);
        service.Scan();

        var importFolders = Directory.GetDirectories(Path.Combine(scratch.BackupRoot, "imports"));
        await Assert.That(importFolders).Count().IsEqualTo(1);
        await Assert.That(Path.GetFileName(importFolders[0])).StartsWith("rules-");
        var copy = Path.Combine(importFolders[0], "rules.20261028T153012Z.md");
        await Assert.That(File.ReadAllText(copy)).IsEqualTo("rule text");
    }

    [Test]
    public async Task Scan_SameNamedImportsInDifferentDirectories_GetSeparateFolders()
    {
        using var scratch = new Scratch();
        scratch.WriteClaude(Path.Combine("a", "rules.md"), "from a");
        scratch.WriteClaude(Path.Combine("b", "rules.md"), "from b");
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "@a/rules.md\n@b/rules.md");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Scan();

        var folders = Directory.GetDirectories(Path.Combine(scratch.BackupRoot, "imports"));
        await Assert.That(folders).Count().IsEqualTo(2);
        var contents = folders.SelectMany(Directory.GetFiles).Select(File.ReadAllText).ToList();
        await Assert.That(contents).IsEquivalentTo(new[] { "from a", "from b" });
    }

    [Test]
    public async Task Scan_LockedFile_DoesNotThrowAndWritesNothing()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "locked");
        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());

        using (new FileStream(claudeMd, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            service.Scan();
        }

        await Assert.That(scratch.RootBackups()).IsEmpty();

        // Once the lock is gone the next scan picks it up.
        service.Scan();
        await Assert.That(scratch.RootBackups()).Count().IsEqualTo(1);
    }

    [Test]
    public async Task Start_BacksUpImmediately()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "startup");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Start();

        await Assert.That(await scratch.WaitForRootBackups(1)).IsTrue();
    }

    [Test]
    public async Task Start_ExternalEditAndTruncation_AreBackedUp()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Start();
        await Assert.That(await scratch.WaitForRootBackups(1)).IsTrue();

        File.WriteAllText(claudeMd, "two");
        await Assert.That(await scratch.WaitForRootBackups(2)).IsTrue();

        File.WriteAllText(claudeMd, string.Empty);
        await Assert.That(await scratch.WaitForRootBackups(3)).IsTrue();
    }

    [Test]
    public async Task Start_DeleteAndRecreate_IsBackedUp()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Start();
        await Assert.That(await scratch.WaitForRootBackups(1)).IsTrue();

        File.Delete(claudeMd);
        await Task.Delay(300);
        File.WriteAllText(claudeMd, "recreated");

        await Assert.That(await scratch.WaitForRootBackups(2)).IsTrue();
    }

    [Test]
    public async Task Start_ImportAddedLater_IsBackedUpAndWatched()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "no imports yet");
        var importPath = scratch.WriteClaude(Path.Combine("sub", "extra.md"), "extra v1");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Start();
        await Assert.That(await scratch.WaitForRootBackups(1)).IsTrue();

        File.WriteAllText(claudeMd, "@sub/extra.md");
        await Assert.That(await scratch.WaitForImportBackups(1)).IsTrue();

        File.WriteAllText(importPath, "extra v2");
        await Assert.That(await scratch.WaitForImportBackups(2)).IsTrue();
    }

    [Test]
    public async Task Stop_NoFurtherBackups()
    {
        using var scratch = new Scratch();
        var claudeMd = scratch.WriteClaude("CLAUDE.md", "one");

        using var service = scratch.CreateService(claudeMd, scratch.TickingClock());
        service.Start();
        await Assert.That(await scratch.WaitForRootBackups(1)).IsTrue();

        service.Stop();
        File.WriteAllText(claudeMd, "two");
        await Task.Delay(500);

        await Assert.That(scratch.RootBackups()).Count().IsEqualTo(1);
    }

    private sealed class Scratch : IDisposable
    {
        private readonly string root = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());

        public Scratch()
        {
            Directory.CreateDirectory(this.ClaudeDir);
        }

        public string ClaudeDir => Path.Combine(this.root, "claude");

        public string BackupRoot => Path.Combine(this.root, "backups", "claude.md");

        public string WriteClaude(string relativePath, string content)
        {
            var path = Path.Combine(this.ClaudeDir, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
            return path;
        }

        public ClaudeMdBackupService CreateService(string claudeMdPath, Func<DateTime> clock) =>
            new(claudeMdPath, this.BackupRoot, TimeSpan.FromMilliseconds(50), clock);

        // Each call is one second later, so distinct versions get distinct file names.
        public Func<DateTime> TickingClock()
        {
            var next = FixedNow;
            return () => next = next.AddSeconds(1);
        }

        public string[] RootBackups() =>
            Directory.Exists(this.BackupRoot)
                ? Directory.GetFiles(this.BackupRoot, "claude.*.md")
                : Array.Empty<string>();

        public string[] ImportBackups() =>
            Directory.Exists(Path.Combine(this.BackupRoot, "imports"))
                ? Directory.GetFiles(Path.Combine(this.BackupRoot, "imports"), "*.md", SearchOption.AllDirectories)
                : Array.Empty<string>();

        public Task<bool> WaitForRootBackups(int count) => WaitUntil(() => this.RootBackups().Length >= count);

        public Task<bool> WaitForImportBackups(int count) => WaitUntil(() => this.ImportBackups().Length >= count);

        public void Dispose()
        {
            try
            {
                Directory.Delete(this.root, recursive: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }

        private static async Task<bool> WaitUntil(Func<bool> condition)
        {
            for (var i = 0; i < 100; i++)
            {
                if (condition())
                {
                    return true;
                }

                await Task.Delay(50);
            }

            return condition();
        }
    }
}
