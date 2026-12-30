using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// Setting values are passed around as the JSON text they have in the file (true, "5m"), so that
/// a value of any type can be compared, shown and left alone. A null reference always means the
/// setting is absent, never a JSON null.
/// </summary>
internal static class ClaudeSettingJson
{
    public const string True = "true";
    public const string False = "false";

    // Relaxed escaping so saving doesn't rewrite non-ASCII text, or the likes of & and > in hook
    // commands, as \u escapes. It's only unsafe for JSON embedded in HTML.
    private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static string FromText(string text) => JsonSerializer.Serialize(text, Options);

    public static string FromNode(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? FromText(text) : node?.ToJsonString(Options) ?? "null";

    /// <summary>The string a value holds; null if it's absent or not a string.</summary>
    public static string? ToText(string? json) => json?.StartsWith('"') == true ? JsonSerializer.Deserialize<string>(json) : null;
}
