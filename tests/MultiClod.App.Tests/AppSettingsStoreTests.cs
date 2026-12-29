using MultiClod.App.Persistence;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class AppSettingsStoreTests
{
    [Test]
    public async Task Load_NoFile_SubscriptionPeriodIsOffWithDayOne()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            var settings = new AppSettingsStore(dir).Load();

            await Assert.That(settings.SubscriptionPeriodEnabled).IsFalse();
            await Assert.That(settings.SubscriptionStartDay).IsEqualTo(1);
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Test]
    public async Task Load_NoFile_DefaultPermissionModeIsClaudeDefault()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            var settings = new AppSettingsStore(dir).Load();

            await Assert.That(settings.DefaultPermissionMode).IsEqualTo(ClaudePermissionMode.ClaudeDefault);
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Test]
    public async Task Load_SavedManualPermissionMode_StaysManual()
    {
        // Files written before ClaudeDefault existed store "manual" by name - it must not shift to the new member.
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"defaultPermissionMode\": \"manual\" }");

            var settings = new AppSettingsStore(dir).Load();

            await Assert.That(settings.DefaultPermissionMode).IsEqualTo(ClaudePermissionMode.Manual);
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Test]
    public async Task SaveThenLoad_RoundTripsSubscriptionPeriod()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            var store = new AppSettingsStore(dir);
            store.Save(new AppSettings { SubscriptionPeriodEnabled = true, SubscriptionStartDay = 14 });

            var loaded = new AppSettingsStore(dir).Load();

            await Assert.That(loaded.SubscriptionPeriodEnabled).IsTrue();
            await Assert.That(loaded.SubscriptionStartDay).IsEqualTo(14);
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Test]
    public async Task Load_NoFile_BackUpClaudeMdIsOn()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            await Assert.That(new AppSettingsStore(dir).Load().BackUpClaudeMd).IsTrue();
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Test]
    public async Task SaveThenLoad_RoundTripsBackUpClaudeMdOff()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        try
        {
            new AppSettingsStore(dir).Save(new AppSettings { BackUpClaudeMd = false });

            await Assert.That(new AppSettingsStore(dir).Load().BackUpClaudeMd).IsFalse();
        }
        finally
        {
            TryDelete(dir);
        }
    }

    private static void TryDelete(string path)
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
