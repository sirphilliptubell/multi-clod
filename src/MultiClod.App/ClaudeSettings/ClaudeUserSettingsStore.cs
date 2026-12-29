using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using MultiClod.App.Context;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// Reads and edits Claude Code's own user-level settings.json - a file this app doesn't own, that
/// Claude and other programs also write. So, unlike Persistence.JsonFileStore, it never treats an
/// unreadable file as empty, never swallows a failed save, and each save re-reads the file and
/// changes a single key of its JSON DOM, leaving everything else (including keys this app has
/// never heard of) as it was.
/// </summary>
internal sealed class ClaudeUserSettingsStore
{
    private const string RetentionKey = "cleanupPeriodDays";
    private const string PermissionsKey = "permissions";
    private const string DefaultModeKey = "defaultMode";

    // Relaxed escaping so saving doesn't rewrite non-ASCII text, or the likes of & and > in hook
    // commands, as \u escapes. It's only unsafe for JSON embedded in HTML.
    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    // pathOverride exists so tests never touch the real file - ClaudeConfigDirectory.Root is
    // resolved once per process from CLAUDE_CONFIG_DIR.
    public ClaudeUserSettingsStore(string? pathOverride = null)
    {
        this.FilePath = pathOverride ?? Path.Combine(ClaudeConfigDirectory.Root, "settings.json");
    }

    public string FilePath { get; }

    public ClaudeUserSettingsSnapshot Load()
    {
        var (root, _, error) = this.Read();
        if (root is null)
        {
            return new ClaudeUserSettingsSnapshot { Error = error };
        }

        return new ClaudeUserSettingsSnapshot
        {
            Retention = root.TryGetPropertyValue(RetentionKey, out var days) ? ParseRetention(days) : SessionRetention.Default,
            DefaultPermissionMode = root[PermissionsKey] is JsonObject permissions
                && permissions.TryGetPropertyValue(DefaultModeKey, out var mode)
                    ? ToRawText(mode)
                    : null,
        };
    }

    /// <summary>Returns null on success, otherwise why nothing was saved.</summary>
    public string? SaveRetention(SessionRetention retention)
    {
        if (retention.InvalidText is not null)
        {
            throw new ArgumentException("An invalid retention period can't be saved.", nameof(retention));
        }

        return this.Edit(root =>
        {
            if (retention.Days is not { } days)
            {
                return root.Remove(RetentionKey);
            }

            root[RetentionKey] = days;
            return true;
        });
    }

    /// <summary>
    /// Null removes the setting, so Claude's built-in default applies. Returns null on success,
    /// otherwise why nothing was saved.
    /// </summary>
    public string? SaveDefaultPermissionMode(string? mode)
    {
        return this.Edit(root =>
        {
            var permissions = root[PermissionsKey] as JsonObject;
            if (mode is null)
            {
                if (permissions is null || !permissions.Remove(DefaultModeKey))
                {
                    return false;
                }

                if (permissions.Count == 0)
                {
                    root.Remove(PermissionsKey);
                }

                return true;
            }

            if (permissions is null)
            {
                permissions = new JsonObject();
                root[PermissionsKey] = permissions;
            }

            permissions[DefaultModeKey] = mode;
            return true;
        });
    }

    // apply returns whether it changed anything - if not, the file isn't rewritten (or created).
    private string? Edit(Func<JsonObject, bool> apply)
    {
        var (root, originalText, error) = this.Read();
        if (root is null)
        {
            return error;
        }

        if (!apply(root))
        {
            return null;
        }

        var json = root.ToJsonString(WriteOptions);

        // The serializer always uses the platform's line ending; keep whatever the file had. Raw
        // line breaks can't occur inside JSON strings, so this only ever touches formatting.
        json = json.ReplaceLineEndings(originalText?.Contains("\r\n") == true ? "\r\n" : "\n");
        if (originalText is null || originalText.EndsWith('\n'))
        {
            json += json.Contains("\r\n") ? "\r\n" : "\n";
        }

        return this.Write(json);
    }

    private (JsonObject? Root, string? Text, string? Error) Read()
    {
        try
        {
            if (!File.Exists(this.FilePath))
            {
                return (new JsonObject(), null, null);
            }

            var text = File.ReadAllText(this.FilePath);
            if (JsonNode.Parse(text) is not JsonObject root)
            {
                return (null, text, "The file doesn't contain a JSON object.");
            }

            // Duplicate keys are only detected (as an ArgumentException) once an object is first
            // looked into, so both objects this class edits are forced here.
            _ = root.Count;
            if (root.TryGetPropertyValue(PermissionsKey, out var permissions))
            {
                if (permissions is not JsonObject permissionsObject)
                {
                    return (null, text, "\"permissions\" isn't a JSON object.");
                }

                _ = permissionsObject.Count;
            }

            return (root, text, null);
        }
        catch (JsonException ex)
        {
            return (null, null, $"The file isn't valid JSON (problem near line {(ex.LineNumber ?? 0) + 1}).");
        }
        catch (ArgumentException)
        {
            return (null, null, "The file sets the same key more than once.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (null, null, ex.Message);
        }
    }

    private string? Write(string json)
    {
        string? tempPath = null;
        try
        {
            // Moving over a symbolic link (e.g. a dotfiles setup) would replace the link itself,
            // so write to whatever it finally points at.
            var target = File.Exists(this.FilePath)
                ? File.ResolveLinkTarget(this.FilePath, returnFinalTarget: true)?.FullName ?? this.FilePath
                : this.FilePath;

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            tempPath = $"{target}.{Guid.NewGuid():N}.tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, target, overwrite: true);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TryDelete(tempPath);
            return ex.Message;
        }
    }

    private static void TryDelete(string? path)
    {
        try
        {
            if (path is not null)
            {
                File.Delete(path);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The save failure itself is already being reported; a stray temp file is harmless.
        }
    }

    private static SessionRetention ParseRetention(JsonNode? node)
    {
        // Via double so that 30.0 counts as 30, as it does for Claude (a JavaScript number).
        if (node is JsonValue value
            && value.GetValueKind() == JsonValueKind.Number
            && value.TryGetValue<double>(out var number)
            && number is >= SessionRetention.MinDays and <= SessionRetention.MaxDays
            && number == Math.Floor(number))
        {
            return SessionRetention.FromDays((int)number);
        }

        return SessionRetention.Invalid(node?.ToJsonString(WriteOptions) ?? "null");
    }

    private static string ToRawText(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : node?.ToJsonString(WriteOptions) ?? "null";
}
