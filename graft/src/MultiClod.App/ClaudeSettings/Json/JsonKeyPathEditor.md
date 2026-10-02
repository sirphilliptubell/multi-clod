# src/MultiClod.App/ClaudeSettings/Json/JsonKeyPathEditor.cs

- SettingsFormatException · class · L10-L16 — internal sealed class SettingsFormatException : Exception
- SettingsFormatException · method · L12-L15 — public SettingsFormatException(string message, Exception? inner = null)
- SettingsConflictException · class · L22-L28 — internal sealed class SettingsConflictException : Exception
- SettingsConflictException · method · L24-L27 — public SettingsConflictException(string message)
- JsonKeyPathEditor · class · L36-L275 — internal static class JsonKeyPathEditor
- Parse · method · L47-L68 — public static JsonObject Parse(string json)
- Serialize · method · L70-L70 — public static string Serialize(JsonObject root) => root.ToJsonString(IndentedOptions);
- TryGetNode · method · L76-L85 — public static bool TryGetNode(JsonObject root, JsonPath path, out JsonNode? node)
- SetValue · method · L88-L98 — public static bool SetValue(JsonObject root, JsonPath path, JsonNode? value)
- Remove · method · L104-L117 — public static bool Remove(JsonObject root, JsonPath path, bool pruneEmptyAncestors = true)
- AddToArray · method · L124-L136 — public static bool AddToArray(JsonObject root, JsonPath path, JsonNode item)
- RemoveFromArray · method · L144-L174 — public static bool RemoveFromArray(JsonObject root, JsonPath path, Func<JsonNode?, bool> match, bool pruneEmptyAncestors = true)
- ReplaceInArray · method · L182-L206 — public static bool ReplaceInArray(JsonObject root, JsonPath path, int index, JsonNode expected, JsonNode replacement)
- ToText · method · L208-L208 — private static string ToText(JsonNode? node) => node?.ToJsonString(CompactOptions) ?? "null";
- GetOrCreateParent · method · L210-L227 — private static JsonObject GetOrCreateParent(JsonObject root, JsonPath path)
- GetOrCreateArray · method · L229-L239 — private static JsonArray GetOrCreateArray(JsonObject parent, JsonPath path)
- TryGetParent · method · L242-L258 — private static bool TryGetParent(JsonObject root, JsonPath path, out JsonObject parent, out List<(JsonObject Parent, string Key)> chain)
- PruneEmpty · method · L260-L274 — private static void PruneEmpty(List<(JsonObject Parent, string Key)> chain)
