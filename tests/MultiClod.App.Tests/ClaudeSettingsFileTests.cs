using System.IO;
using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings;
using MultiClod.App.ClaudeSettings.Json;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeSettingsFileTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "multiclod-settings-" + Guid.NewGuid().ToString("N"));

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

    private ClaudeSettingsFile Open() => new(this.SettingsPath);

    private void Seed(string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(this.SettingsPath)!);
        File.WriteAllText(this.SettingsPath, text);
    }

    [Test]
    public async Task Edit_NoChangeOnMissingFile_CreatesNothing()
    {
        var written = this.Open().Edit(_ => false);

        await Assert.That(written).IsFalse();
        await Assert.That(File.Exists(this.SettingsPath)).IsFalse();
        await Assert.That(Directory.Exists(Path.GetDirectoryName(this.SettingsPath)!)).IsFalse();
    }

    [Test]
    public async Task Edit_FirstChange_CreatesFolderAndFile()
    {
        var written = this.Open().Edit(root => JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("one")!));

        await Assert.That(written).IsTrue();
        await Assert.That(JsonNode.Parse(File.ReadAllText(this.SettingsPath))!.ToJsonString()).IsEqualTo("""{"autoMode":{"allow":["one"]}}""");
    }

    [Test]
    public async Task Edit_PreservesUnrelatedKeysAndOrder_AndWritesNoBom()
    {
        this.Seed("""{"hooks":{"Stop":[]},"model":"sonnet","permissions":{"allow":["Edit"]}}""");

        this.Open().Edit(root => JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("one")!));

        var bytes = File.ReadAllBytes(this.SettingsPath);
        await Assert.That(bytes[0]).IsNotEqualTo((byte)0xEF);
        await Assert.That(JsonNode.Parse(bytes)!.ToJsonString())
            .IsEqualTo("""{"hooks":{"Stop":[]},"model":"sonnet","permissions":{"allow":["Edit"]},"autoMode":{"allow":["one"]}}""");
    }

    [Test]
    public async Task Edit_LeavesNoTempFileBehind()
    {
        this.Seed("{}");

        this.Open().Edit(root => JsonKeyPathEditor.SetValue(root, new JsonPath("model"), JsonValue.Create("opus")));

        var files = Directory.GetFiles(Path.GetDirectoryName(this.SettingsPath)!).Select(Path.GetFileName).ToArray();
        await Assert.That(files).IsEquivalentTo(new[] { "settings.json" });
    }

    [Test]
    public async Task Edit_UnparsableFile_Throws_AndLeavesBytesUnchanged()
    {
        const string original = "{ \"a\": 1, // a comment\n}";
        this.Seed(original);

        await Assert.That(() => this.Open().Edit(root => JsonKeyPathEditor.SetValue(root, new JsonPath("a"), JsonValue.Create(2))))
            .Throws<SettingsFormatException>();
        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo(original);
    }

    [Test]
    public async Task Edit_ReadOnlyFile_ThrowsIoException_AndLeavesContentUnchanged()
    {
        this.Seed("""{"a":1}""");
        File.SetAttributes(this.SettingsPath, FileAttributes.ReadOnly);

        await Assert.That(() => this.Open().Edit(root => JsonKeyPathEditor.SetValue(root, new JsonPath("a"), JsonValue.Create(2))))
            .Throws<SettingsIoException>();
        await Assert.That(File.ReadAllText(this.SettingsPath)).IsEqualTo("""{"a":1}""");
        await Assert.That(Directory.GetFiles(Path.GetDirectoryName(this.SettingsPath)!).Length).IsEqualTo(1);
    }

    [Test]
    public async Task Edit_ReadsFreshEachTime_SoExternalChangesSurvive()
    {
        this.Seed("""{"model":"sonnet"}""");
        var file = this.Open();
        file.Edit(root => JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("one")!));

        File.WriteAllText(this.SettingsPath, """{"model":"opus","autoMode":{"allow":["one"]}}""");
        file.Edit(root => JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("two")!));

        await Assert.That(JsonNode.Parse(File.ReadAllText(this.SettingsPath))!.ToJsonString())
            .IsEqualTo("""{"model":"opus","autoMode":{"allow":["one","two"]}}""");
    }

    [Test]
    public async Task ReadText_MissingFile_IsEmpty()
    {
        await Assert.That(this.Open().ReadText()).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task ReadDocument_ErrorNamesTheFile()
    {
        this.Seed("[1]");

        var ex = await Assert.That(() => this.Open().ReadDocument()).Throws<SettingsFormatException>();

        await Assert.That(ex!.Message).Contains(this.SettingsPath);
    }
}
