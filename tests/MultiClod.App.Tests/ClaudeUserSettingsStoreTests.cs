using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeUserSettingsStoreTests
{
    [Test]
    public async Task Load_MissingFile_IsUsableWithDefaults()
    {
        using var scratch = new Scratch();

        var snapshot = scratch.Store.Load();

        await Assert.That(snapshot.Error).IsNull();
        await Assert.That(snapshot.Retention.IsDefault).IsTrue();
        await Assert.That(snapshot.DefaultPermissionMode).IsNull();
        await Assert.That(File.Exists(scratch.FilePath)).IsFalse();
    }

    [Test]
    public async Task Load_KeysAbsent_AreDefaults()
    {
        using var scratch = new Scratch("""{ "model": "opus", "permissions": { "allow": [] } }""");

        var snapshot = scratch.Store.Load();

        await Assert.That(snapshot.Error).IsNull();
        await Assert.That(snapshot.Retention.IsDefault).IsTrue();
        await Assert.That(snapshot.DefaultPermissionMode).IsNull();
    }

    [Test]
    public async Task Load_KeysSet_AreReturned()
    {
        using var scratch = new Scratch("""{ "cleanupPeriodDays": 30, "permissions": { "defaultMode": "plan" } }""");

        var snapshot = scratch.Store.Load();

        await Assert.That(snapshot.Retention.Days).IsEqualTo(30);
        await Assert.That(snapshot.Retention.IsDefault).IsFalse();
        await Assert.That(snapshot.DefaultPermissionMode).IsEqualTo("plan");
    }

    [Test]
    [Arguments("0")]
    [Arguments("1.5")]
    [Arguments("36501")]
    [Arguments("null")]
    [Arguments("\"30\"")]
    public async Task Load_UnusableRetention_IsReportedAsInvalid(string value)
    {
        using var scratch = new Scratch($$"""{ "cleanupPeriodDays": {{value}} }""");

        var snapshot = scratch.Store.Load();

        await Assert.That(snapshot.Error).IsNull();
        await Assert.That(snapshot.Retention.InvalidText).IsEqualTo(value);
    }

    [Test]
    [Arguments("")]
    [Arguments("{ \"model\": ")]
    [Arguments("{ \"model\": \"opus\", } // comment")]
    [Arguments("[]")]
    [Arguments("null")]
    [Arguments("{ \"permissions\": \"plan\" }")]
    [Arguments("{ \"model\": \"a\", \"model\": \"b\" }")]
    [Arguments("{ \"permissions\": { \"defaultMode\": \"plan\", \"defaultMode\": \"auto\" } }")]
    [Arguments("{ \"attribution\": { \"pr\": \"a\", \"pr\": \"b\" } }")]
    public async Task UnusableFile_ReportsErrorAndIsNeverWritten(string content)
    {
        using var scratch = new Scratch(content);

        await Assert.That(scratch.Store.Load().Error).IsNotNull();
        await Assert.That(scratch.Store.SaveRetention(SessionRetention.FromDays(90))).IsNotNull();
        await Assert.That(scratch.Store.SaveDefaultPermissionMode("plan")).IsNotNull();
        await Assert.That(scratch.Store.SaveDefaultPermissionMode(null)).IsNotNull();
        await Assert.That(scratch.Store.SaveValue("model", "\"opus\"")).IsNotNull();
        await Assert.That(scratch.Store.SaveAttribution(ClaudeChoiceSetting.CommitCredit, "\"\"")).IsNotNull();

        await Assert.That(File.ReadAllText(scratch.FilePath)).IsEqualTo(content);
        await Assert.That(scratch.FileCount).IsEqualTo(1);
    }

    [Test]
    public async Task Save_KeepsEverythingElseInOrder()
    {
        const string Original = """
            {
              "zeta": 1.0,
              "hooks": { "Stop": [{ "command": "a && b > 'c' é 日本" }] },
              "cleanupPeriodDays": 365,
              "alpha": null
            }
            """;
        using var scratch = new Scratch(Original.ReplaceLineEndings("\n"));

        await Assert.That(scratch.Store.SaveRetention(SessionRetention.FromDays(60))).IsNull();

        var text = File.ReadAllText(scratch.FilePath);
        var root = JsonNode.Parse(text)!.AsObject();
        await Assert.That(string.Join(",", root.Select(p => p.Key))).IsEqualTo("zeta,hooks,cleanupPeriodDays,alpha");
        await Assert.That((int)root["cleanupPeriodDays"]!).IsEqualTo(60);
        await Assert.That(text).Contains("a && b > 'c' é 日本");
        await Assert.That(text).Contains("1.0");
        await Assert.That(text).DoesNotContain("\r");
        await Assert.That(scratch.FileCount).IsEqualTo(1);
    }

    [Test]
    public async Task Save_KeepsChangesMadeSinceLoading()
    {
        using var scratch = new Scratch("""{ "model": "opus" }""");
        scratch.Store.Load();
        File.WriteAllText(scratch.FilePath, """{ "model": "sonnet" }""");

        scratch.Store.SaveRetention(SessionRetention.FromDays(90));

        var root = JsonNode.Parse(File.ReadAllText(scratch.FilePath))!;
        await Assert.That((string)root["model"]!).IsEqualTo("sonnet");
        await Assert.That((int)root["cleanupPeriodDays"]!).IsEqualTo(90);
    }

    [Test]
    public async Task Save_MissingFile_IsCreatedOnlyForARealValue()
    {
        using var scratch = new Scratch();

        await Assert.That(scratch.Store.SaveRetention(SessionRetention.Default)).IsNull();
        await Assert.That(scratch.Store.SaveDefaultPermissionMode(null)).IsNull();
        await Assert.That(File.Exists(scratch.FilePath)).IsFalse();

        await Assert.That(scratch.Store.SaveRetention(SessionRetention.FromDays(180))).IsNull();
        await Assert.That(scratch.Store.Load().Retention.Days).IsEqualTo(180);
    }

    [Test]
    public async Task SaveRetention_Default_RemovesTheKey()
    {
        using var scratch = new Scratch("""{ "cleanupPeriodDays": 90, "model": "opus" }""");

        scratch.Store.SaveRetention(SessionRetention.Default);

        var root = JsonNode.Parse(File.ReadAllText(scratch.FilePath))!.AsObject();
        await Assert.That(root.ContainsKey("cleanupPeriodDays")).IsFalse();
        await Assert.That(root.ContainsKey("model")).IsTrue();
    }

    [Test]
    public async Task SaveDefaultPermissionMode_KeepsOtherPermissions()
    {
        using var scratch = new Scratch("""{ "permissions": { "allow": ["Read"], "defaultMode": "auto" } }""");

        scratch.Store.SaveDefaultPermissionMode("plan");
        await Assert.That(scratch.Store.Load().DefaultPermissionMode).IsEqualTo("plan");

        scratch.Store.SaveDefaultPermissionMode(null);
        await Assert.That(scratch.Store.Load().DefaultPermissionMode).IsNull();

        var root = JsonNode.Parse(File.ReadAllText(scratch.FilePath))!;
        await Assert.That((string)root["permissions"]!["allow"]![0]!).IsEqualTo("Read");
    }

    [Test]
    public async Task SaveDefaultPermissionMode_RemovingTheOnlyPermission_RemovesPermissions()
    {
        using var scratch = new Scratch("""{ "permissions": { "defaultMode": "auto" }, "model": "opus" }""");

        scratch.Store.SaveDefaultPermissionMode(null);

        var root = JsonNode.Parse(File.ReadAllText(scratch.FilePath))!.AsObject();
        await Assert.That(root.ContainsKey("permissions")).IsFalse();
    }

    [Test]
    public async Task Load_Values_KeepsTypesAndLeavesOutAbsentOnes()
    {
        using var scratch = new Scratch("""{ "model": "opus", "autoCompactEnabled": "yes", "language": null, "theme": "dark" }""");

        var snapshot = scratch.Store.Load();

        await Assert.That(snapshot.Error).IsNull();
        await Assert.That(snapshot.GetValue("model")).IsEqualTo("\"opus\"");
        await Assert.That(snapshot.GetValue("autoCompactEnabled")).IsEqualTo("\"yes\"");
        await Assert.That(snapshot.GetValue("language")).IsEqualTo("null");
        await Assert.That(snapshot.GetValue("outputStyle")).IsNull();
        await Assert.That(snapshot.GetValue("theme")).IsNull();
    }

    [Test]
    public async Task SaveValue_KeepsEverythingElseInOrder()
    {
        using var scratch = new Scratch("""{ "zeta": 1.0, "language": "x", "attribution": false, "alpha": null }""");

        await Assert.That(scratch.Store.SaveValue("language", ClaudeSettingJson.FromText("日本語 & \"more\""))).IsNull();
        await Assert.That(scratch.Store.SaveValue("autoMemoryEnabled", "false")).IsNull();

        var root = JsonNode.Parse(File.ReadAllText(scratch.FilePath))!.AsObject();
        await Assert.That(root.ToJsonString(new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            .IsEqualTo("""{"zeta":1.0,"language":"日本語 & \"more\"","attribution":false,"alpha":null,"autoMemoryEnabled":false}""");
        await Assert.That(ClaudeSettingJson.ToText(scratch.Store.Load().GetValue("language"))).IsEqualTo("日本語 & \"more\"");

        await Assert.That(scratch.Store.SaveValue("language", null)).IsNull();
        await Assert.That(scratch.Store.Load().GetValue("language")).IsNull();
    }

    [Test]
    public async Task SaveValue_RemovingFromAMissingFile_CreatesNothing()
    {
        using var scratch = new Scratch();

        await Assert.That(scratch.Store.SaveValue("model", null)).IsNull();
        await Assert.That(scratch.Store.SaveAttribution(ClaudeChoiceSetting.CommitCredit, null)).IsNull();
        await Assert.That(File.Exists(scratch.FilePath)).IsFalse();

        await Assert.That(scratch.Store.SaveAttribution(ClaudeChoiceSetting.CommitCredit, "\"\"")).IsNull();
        await Assert.That(scratch.Store.Load().Attribution.Resolve(ClaudeChoiceSetting.CommitCredit).Label).IsEqualTo("Off");
    }

    [Test]
    public async Task Save_ReadOnlyFile_ReportsErrorAndLeavesFileIntact()
    {
        const string Content = """{ "cleanupPeriodDays": 90 }""";
        using var scratch = new Scratch(Content);
        File.SetAttributes(scratch.FilePath, FileAttributes.ReadOnly);
        try
        {
            await Assert.That(scratch.Store.SaveRetention(SessionRetention.FromDays(180))).IsNotNull();
            await Assert.That(File.ReadAllText(scratch.FilePath)).IsEqualTo(Content);
            await Assert.That(scratch.FileCount).IsEqualTo(1);
        }
        finally
        {
            File.SetAttributes(scratch.FilePath, FileAttributes.Normal);
        }
    }

    [Test]
    public async Task Save_SymbolicLink_UpdatesTheTargetAndKeepsTheLink()
    {
        using var scratch = new Scratch();
        var target = Path.Combine(scratch.Directory, "dotfiles.json");
        File.WriteAllText(target, "{}");
        try
        {
            File.CreateSymbolicLink(scratch.FilePath, target);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Skip.Test("Creating symbolic links isn't permitted on this machine.");
        }

        await Assert.That(scratch.Store.SaveRetention(SessionRetention.FromDays(90))).IsNull();

        await Assert.That(new FileInfo(scratch.FilePath).LinkTarget).IsNotNull();
        await Assert.That(File.ReadAllText(target)).Contains("90");
    }

    [Test]
    [Arguments("""{}""", null)]
    [Arguments("""{ "permissions": {} }""", null)]
    [Arguments("""{ "permissions": { "blockWritesOutsideWorkingDirectories": true } }""", "true")]
    [Arguments("""{ "permissions": { "blockWritesOutsideWorkingDirectories": false } }""", "false")]
    [Arguments("""{ "permissions": { "blockWritesOutsideWorkingDirectories": null } }""", "null")]
    [Arguments("""{ "permissions": { "blockWritesOutsideWorkingDirectories": "yes" } }""", "\"yes\"")]
    public async Task Load_BlockOutsideEdits(string content, string? expected)
    {
        using var scratch = new Scratch(content);

        await Assert.That(scratch.Store.Load().BlockOutsideEdits).IsEqualTo(expected);
    }

    [Test]
    public async Task SaveBlockOutsideEdits_KeepsOtherPermissions()
    {
        const string Content = """{"permissions":{"allow":["Bash(ls)"],"defaultMode":"plan"},"model":"opus"}""";
        using var scratch = new Scratch(Content);

        await Assert.That(scratch.Store.SaveBlockOutsideEdits("true")).IsNull();
        await Assert.That(Compact(scratch)).IsEqualTo(
            """{"permissions":{"allow":["Bash(ls)"],"defaultMode":"plan","blockWritesOutsideWorkingDirectories":true},"model":"opus"}""");

        await Assert.That(scratch.Store.SaveBlockOutsideEdits(null)).IsNull();
        await Assert.That(Compact(scratch)).IsEqualTo(Content);
    }

    [Test]
    public async Task SaveBlockOutsideEdits_CreatesAndRemovesPermissions()
    {
        using var scratch = new Scratch();

        await Assert.That(scratch.Store.SaveBlockOutsideEdits("true")).IsNull();
        await Assert.That(Compact(scratch)).IsEqualTo("""{"permissions":{"blockWritesOutsideWorkingDirectories":true}}""");

        await Assert.That(scratch.Store.SaveBlockOutsideEdits(null)).IsNull();
        await Assert.That(Compact(scratch)).IsEqualTo("{}");
    }

    private static string Compact(Scratch scratch) =>
        System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(scratch.FilePath))!.ToJsonString();

    private sealed class Scratch : IDisposable
    {
        public Scratch(string? content = null)
        {
            this.Directory = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
            System.IO.Directory.CreateDirectory(this.Directory);
            this.FilePath = Path.Combine(this.Directory, "settings.json");
            this.Store = new ClaudeUserSettingsStore(this.FilePath);
            if (content is not null)
            {
                File.WriteAllText(this.FilePath, content);
            }
        }

        public string Directory { get; }

        public string FilePath { get; }

        public ClaudeUserSettingsStore Store { get; }

        public int FileCount => System.IO.Directory.GetFiles(this.Directory).Length;

        public void Dispose()
        {
            try
            {
                System.IO.Directory.Delete(this.Directory, recursive: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}
