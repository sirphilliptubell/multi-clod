using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings.Json;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// What the page shows after loading or after an edit. <see cref="Settings"/> is null when the file
/// cannot be shown at all (then <see cref="Error"/> says why and the controls are disabled). When both
/// are set, the edit failed but the file is still readable, so the page shows what is on disk next to
/// the error.
/// </summary>
internal sealed record AutoModeState(AutoModeSettings? Settings, string? Error)
{
    public bool IsEditable => this.Settings is not null;
}

/// <summary>
/// The operations the Auto mode section performs on the user's Claude <c>settings.json</c>. Every
/// operation re-reads the file, validates that the <c>autoMode</c> block still has an editable shape,
/// changes exactly one thing, writes, and returns the state re-read from disk - so the page can never
/// show something the file doesn't contain. Failures come back as <see cref="AutoModeState.Error"/>,
/// never as exceptions. See openspec/specs/claude-settings-editor for the behavior.
/// </summary>
internal sealed class AutoModeSettingsModel
{
    private static readonly JsonPath ClassifyAllShellPath = new(AutoModeListKinds.AutoModeKey, AutoModeListKinds.ClassifyAllShellKey);

    private readonly ClaudeSettingsFile file;

    public AutoModeSettingsModel(ClaudeSettingsFile file)
    {
        this.file = file;
    }

    public string FilePath => this.file.Path;

    public AutoModeState Load()
    {
        try
        {
            return new AutoModeState(AutoModeSettingsParser.Parse(this.file.ReadDocument()), null);
        }
        catch (SettingsFormatException ex)
        {
            return new AutoModeState(null, this.Describe(ex));
        }
        catch (SettingsIoException ex)
        {
            return new AutoModeState(null, ex.Message);
        }
    }

    public AutoModeState AddEntry(AutoModeListKind kind, string text)
    {
        var trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            return this.Load();
        }

        // Typing the marker as an entry means "include defaults"; it must never become a row.
        if (trimmed == AutoModeListKinds.DefaultsMarker)
        {
            return this.SetIncludeDefaults(kind, true);
        }

        return this.Run(root => JsonKeyPathEditor.AddToArray(root, kind.Path(), JsonValue.Create(trimmed)!));
    }

    /// <param name="index">The entry's position in the stored array (<see cref="AutoModeEntry.Index"/>).</param>
    /// <param name="expectedText">The text the row was showing; a mismatch means the file changed underneath the page.</param>
    public AutoModeState EditEntry(AutoModeListKind kind, int index, string expectedText, string newText)
    {
        var trimmed = newText.Trim();
        if (trimmed.Length == 0 || trimmed == AutoModeListKinds.DefaultsMarker)
        {
            return this.Load();
        }

        return this.Run(root =>
        {
            // Editing into the text of a different entry would create a duplicate; leave the list alone.
            if (JsonKeyPathEditor.TryGetNode(root, kind.Path(), out var node)
                && node is JsonArray array
                && array.Where((e, i) => i != index).Any(e => IsString(e, trimmed)))
            {
                return false;
            }

            return JsonKeyPathEditor.ReplaceInArray(root, kind.Path(), index, JsonValue.Create(expectedText)!, JsonValue.Create(trimmed)!);
        });
    }

    public AutoModeState RemoveEntry(AutoModeListKind kind, string text)
    {
        return this.Run(root => JsonKeyPathEditor.RemoveFromArray(root, kind.Path(), e => IsString(e, text)));
    }

    public AutoModeState SetIncludeDefaults(AutoModeListKind kind, bool include)
    {
        return this.Run(root => include
            ? JsonKeyPathEditor.AddToArray(root, kind.Path(), JsonValue.Create(AutoModeListKinds.DefaultsMarker)!)
            : JsonKeyPathEditor.RemoveFromArray(root, kind.Path(), e => IsString(e, AutoModeListKinds.DefaultsMarker)));
    }

    /// <summary>Turning it off removes the key instead of writing <c>false</c>, so the file stays minimal.</summary>
    public AutoModeState SetClassifyAllShell(bool value)
    {
        return this.Run(root => value
            ? JsonKeyPathEditor.SetValue(root, ClassifyAllShellPath, JsonValue.Create(true))
            : JsonKeyPathEditor.Remove(root, ClassifyAllShellPath));
    }

    // Errors raised while reading the file already name it; shape errors from the parser don't.
    private string Describe(SettingsFormatException ex) =>
        ex.Message.Contains(this.file.Path, StringComparison.OrdinalIgnoreCase) ? ex.Message : $"'{this.file.Path}': {ex.Message}";

    // A reload that itself failed already carries the more fundamental error.
    private AutoModeState WithError(AutoModeState state, string error) =>
        state.Error is null ? state with { Error = error } : state;

    private static bool IsString(JsonNode? node, string text) =>
        node is JsonValue value && value.TryGetValue<string>(out var s) && s == text;

    private AutoModeState Run(Func<JsonObject, bool> edit)
    {
        try
        {
            this.file.Edit(root =>
            {
                // The file may have changed since the page last loaded it, so shape is checked again here.
                AutoModeSettingsParser.Parse(root);
                return edit(root);
            });
            return this.Load();
        }
        catch (SettingsFormatException ex)
        {
            return new AutoModeState(null, this.Describe(ex));
        }
        catch (SettingsConflictException ex)
        {
            return this.WithError(this.Load(), $"{ex.Message} The list below was reloaded from the file.");
        }
        catch (SettingsIoException ex)
        {
            return this.WithError(this.Load(), ex.Message);
        }
    }
}
