using System.IO;
using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class AutoModeSettingsModelTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "multiclod-automode-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(this.directory))
        {
            foreach (var file in Directory.EnumerateFiles(this.directory, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(this.directory, recursive: true);
        }
    }

    private string SettingsPath => Path.Combine(this.directory, "claude", "settings.json");

    private AutoModeSettingsModel Open() => new(new ClaudeSettingsFile(this.SettingsPath));

    private void Seed(string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(this.SettingsPath)!);
        File.WriteAllText(this.SettingsPath, text);
    }

    private string FileJson() => JsonNode.Parse(File.ReadAllText(this.SettingsPath))!.ToJsonString();

    // ---- Edit list entries ----

    [Test]
    public async Task AddEntry_AppendsAfterExisting_AndShowsInState()
    {
        this.Seed("""{"autoMode":{"environment":["one"]}}""");

        var state = this.Open().AddEntry(AutoModeListKind.Environment, "  Trusted bucket: s3://acme-builds ");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"environment":["one","Trusted bucket: s3://acme-builds"]}}""");
        await Assert.That(state.Settings!.Get(AutoModeListKind.Environment).Entries.Select(e => e.Text))
            .IsEquivalentTo(new[] { "one", "Trusted bucket: s3://acme-builds" });
        await Assert.That(state.Error).IsNull();
    }

    [Test]
    public async Task EditEntry_ChangesOnlyThatEntry_KeepingPositions()
    {
        this.Seed("""{"autoMode":{"soft_deny":["a","b","c"]}}""");

        this.Open().EditEntry(AutoModeListKind.SoftDeny, 1, "b", "B2");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"soft_deny":["a","B2","c"]}}""");
    }

    [Test]
    public async Task EditEntry_WhenFileChangedUnderneath_ReportsConflict_AndReloads()
    {
        this.Seed("""{"autoMode":{"soft_deny":["a","b"]}}""");
        var model = this.Open();
        File.WriteAllText(this.SettingsPath, """{"autoMode":{"soft_deny":["b","a"]}}""");

        var state = model.EditEntry(AutoModeListKind.SoftDeny, 0, "a", "A2");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"soft_deny":["b","a"]}}""");
        await Assert.That(state.Error).IsNotNull();
        await Assert.That(state.Settings!.Get(AutoModeListKind.SoftDeny).Entries.Select(e => e.Text)).IsEquivalentTo(new[] { "b", "a" });
    }

    [Test]
    public async Task EditEntry_IntoAnotherEntrysText_LeavesListAlone()
    {
        this.Seed("""{"autoMode":{"allow":["a","b"]}}""");

        this.Open().EditEntry(AutoModeListKind.Allow, 1, "b", "a");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["a","b"]}}""");
    }

    [Test]
    public async Task RemoveEntry_RemovesOnlyThatEntry()
    {
        this.Seed("""{"autoMode":{"allow":["a","b"]}}""");

        this.Open().RemoveEntry(AutoModeListKind.Allow, "a");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["b"]}}""");
    }

    [Test]
    public async Task RemoveEntry_Last_RemovesListAndEmptiedAutoMode_KeepsOtherKeys()
    {
        this.Seed("""{"model":"sonnet","autoMode":{"allow":["only"]}}""");

        var state = this.Open().RemoveEntry(AutoModeListKind.Allow, "only");

        await Assert.That(this.FileJson()).IsEqualTo("""{"model":"sonnet"}""");
        await Assert.That(state.Settings!.Get(AutoModeListKind.Allow).Entries.Count).IsEqualTo(0);
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    public async Task AddEntry_Blank_WritesNothing(string text)
    {
        this.Seed("""{"autoMode":{"allow":["a"]}}""");
        var before = File.ReadAllText(this.SettingsPath);

        this.Open().AddEntry(AutoModeListKind.Allow, text);

        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo(before);
    }

    [Test]
    public async Task AddEntry_Duplicate_WritesNothing()
    {
        this.Seed("""{"autoMode":{"allow":["a"]}}""");
        var before = File.ReadAllText(this.SettingsPath);

        this.Open().AddEntry(AutoModeListKind.Allow, "a");

        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo(before);
    }

    // ---- Built-in defaults toggle ----

    [Test]
    public async Task SetIncludeDefaults_OnAddsMarker_OffRemovesIt()
    {
        this.Seed("""{"autoMode":{"soft_deny":["x"]}}""");
        var model = this.Open();

        var on = model.SetIncludeDefaults(AutoModeListKind.SoftDeny, true);
        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"soft_deny":["x","$defaults"]}}""");
        await Assert.That(on.Settings!.Get(AutoModeListKind.SoftDeny).IncludesDefaults).IsTrue();
        await Assert.That(on.Settings!.Get(AutoModeListKind.SoftDeny).Entries.Count).IsEqualTo(1);

        var off = model.SetIncludeDefaults(AutoModeListKind.SoftDeny, false);
        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"soft_deny":["x"]}}""");
        await Assert.That(off.Settings!.Get(AutoModeListKind.SoftDeny).IncludesDefaults).IsFalse();
    }

    [Test]
    public async Task AddEntry_TypedDefaultsMarker_ActsAsToggle_NotRow()
    {
        var state = this.Open().AddEntry(AutoModeListKind.Allow, "$defaults");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["$defaults"]}}""");
        await Assert.That(state.Settings!.Get(AutoModeListKind.Allow).Entries.Count).IsEqualTo(0);
    }

    [Test]
    public async Task EditingOtherEntries_DoesNotMoveDefaultsMarker()
    {
        this.Seed("""{"autoMode":{"allow":["$defaults","a"]}}""");

        this.Open().EditEntry(AutoModeListKind.Allow, 1, "a", "A");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["$defaults","A"]}}""");
    }

    // ---- classifyAllShell ----

    [Test]
    public async Task SetClassifyAllShell_OnWritesTrue_OffRemovesKey()
    {
        this.Seed("""{"model":"sonnet"}""");
        var model = this.Open();

        var on = model.SetClassifyAllShell(true);
        await Assert.That(this.FileJson()).IsEqualTo("""{"model":"sonnet","autoMode":{"classifyAllShell":true}}""");
        await Assert.That(on.Settings!.ClassifyAllShell).IsTrue();

        var off = model.SetClassifyAllShell(false);
        await Assert.That(this.FileJson()).IsEqualTo("""{"model":"sonnet"}""");
        await Assert.That(off.Settings!.ClassifyAllShell).IsFalse();
    }

    // ---- Targeted, non-destructive writes ----

    [Test]
    public async Task OtherSettings_KeepValuesAndOrder()
    {
        this.Seed("""{"permissions":{"allow":["Edit"]},"hooks":{"Stop":[]},"enabledPlugins":{"x@y":true},"autoMode":{"environment":["e"]},"unknownFutureKey":[1,2]}""");

        this.Open().AddEntry(AutoModeListKind.Environment, "f");

        await Assert.That(this.FileJson()).IsEqualTo(
            """{"permissions":{"allow":["Edit"]},"hooks":{"Stop":[]},"enabledPlugins":{"x@y":true},"autoMode":{"environment":["e","f"]},"unknownFutureKey":[1,2]}""");
    }

    [Test]
    public async Task UnknownKeysInsideAutoMode_ArePreserved()
    {
        this.Seed("""{"autoMode":{"someNewKey":{"a":1},"allow":["a"]}}""");

        this.Open().RemoveEntry(AutoModeListKind.Allow, "a");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"someNewKey":{"a":1}}}""");
    }

    [Test]
    public async Task ExternalEditBetweenActions_IsNotOverwritten()
    {
        this.Seed("""{"model":"sonnet"}""");
        var model = this.Open();
        model.AddEntry(AutoModeListKind.Environment, "one");

        File.WriteAllText(this.SettingsPath, """{"model":"opus","autoMode":{"environment":["one"]}}""");
        model.AddEntry(AutoModeListKind.Environment, "two");

        await Assert.That(this.FileJson()).IsEqualTo("""{"model":"opus","autoMode":{"environment":["one","two"]}}""");
    }

    [Test]
    public async Task FirstEdit_CreatesFolderFileAndOnlyThatStructure()
    {
        var state = this.Open().AddEntry(AutoModeListKind.Allow, "first");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["first"]}}""");
        await Assert.That(state.IsEditable).IsTrue();
    }

    [Test]
    public async Task MissingFile_LoadsEmpty_AndCreatesNothing()
    {
        var state = this.Open().Load();

        await Assert.That(state.IsEditable).IsTrue();
        await Assert.That(state.Settings!.Get(AutoModeListKind.Environment).Entries.Count).IsEqualTo(0);
        await Assert.That(File.Exists(this.SettingsPath)).IsFalse();
    }

    // ---- Unreadable or unexpected settings ----

    [Test]
    public async Task InvalidJson_ReportsErrorNamingFile_DisablesEditing_AndLeavesBytes()
    {
        const string original = "{ \"model\": \"x\", // comment\n}";
        this.Seed(original);

        var state = this.Open().AddEntry(AutoModeListKind.Allow, "a");

        await Assert.That(state.IsEditable).IsFalse();
        await Assert.That(state.Error!).Contains(this.SettingsPath);
        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo(original);
        await Assert.That(this.Open().Load().IsEditable).IsFalse();
    }

    [Test]
    public async Task AutoModeNotAnObject_ReportsError_AndLeavesBytes()
    {
        const string original = """{"autoMode":"text"}""";
        this.Seed(original);

        var state = this.Open().SetClassifyAllShell(true);

        await Assert.That(state.IsEditable).IsFalse();
        await Assert.That(state.Error!).Contains("autoMode");
        await Assert.That(state.Error!).Contains(this.SettingsPath);
        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo(original);
    }

    [Test]
    public async Task NonStringEntry_StaysInFile_WhenOtherEntriesChange()
    {
        this.Seed("""{"autoMode":{"allow":["text",42]}}""");

        this.Open().AddEntry(AutoModeListKind.Allow, "more");

        await Assert.That(this.FileJson()).IsEqualTo("""{"autoMode":{"allow":["text",42,"more"]}}""");
    }

    [Test]
    public async Task Recovery_AfterFileIsFixed_LoadsAndEdits()
    {
        this.Seed("{ broken");
        var model = this.Open();
        await Assert.That(model.Load().IsEditable).IsFalse();

        File.WriteAllText(this.SettingsPath, """{"autoMode":{"allow":["a"]}}""");

        await Assert.That(model.Load().IsEditable).IsTrue();
        await Assert.That(model.AddEntry(AutoModeListKind.Allow, "b").Error).IsNull();
    }

    // ---- Page reflects the file ----

    [Test]
    public async Task WriteFailure_ShowsError_AndStateMatchesFile()
    {
        this.Seed("""{"autoMode":{"allow":["a"]}}""");
        File.SetAttributes(this.SettingsPath, FileAttributes.ReadOnly);

        var state = this.Open().AddEntry(AutoModeListKind.Allow, "b");

        await Assert.That(state.Error!).Contains(this.SettingsPath);
        await Assert.That(state.IsEditable).IsTrue();
        await Assert.That(state.Settings!.Get(AutoModeListKind.Allow).Entries.Select(e => e.Text)).IsEquivalentTo(new[] { "a" });
        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo("""{"autoMode":{"allow":["a"]}}""");
    }
}
