using System.Text.Json;
using System.Text.Json.Nodes;

namespace MultiClod.App.ClaudeSettings.Json;

/// <summary>
/// The document is not something the editor can safely change: invalid JSON (including comments and
/// trailing commas), a non-object root, or a value on an edited path that has an unexpected type.
/// </summary>
internal sealed class SettingsFormatException : Exception
{
    public SettingsFormatException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}

/// <summary>
/// The document no longer matches what the caller based its edit on (for example a list entry
/// moved or changed between the page showing it and the user editing it).
/// </summary>
internal sealed class SettingsConflictException : Exception
{
    public SettingsConflictException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Pure edit-by-key-path operations over a JSON object document, so a single key can be changed
/// without deserializing the whole file into a typed model and losing every key it doesn't know
/// about. Adapted from the Greenshades <c>JsonEditor</c>, minus its DI/abstractions dependencies.
/// Operations mutate the supplied <see cref="JsonObject"/> and return whether anything changed.
/// </summary>
internal static class JsonKeyPathEditor
{
    private static readonly JsonSerializerOptions IndentedOptions = new() { WriteIndented = true };
    private static readonly JsonSerializerOptions CompactOptions = new();

    /// <summary>
    /// Parses <paramref name="json"/> as an object; empty or whitespace input is <c>{}</c>.
    /// Comments and trailing commas are deliberately rejected: every edit rewrites the whole
    /// document, which would silently strip a comment.
    /// </summary>
    /// <exception cref="SettingsFormatException">Invalid JSON, or the root is not an object.</exception>
    public static JsonObject Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new JsonObject();
        }

        JsonNode? node;
        try
        {
            // A string that still carries a byte-order mark (e.g. read as raw bytes elsewhere) is
            // rejected by System.Text.Json, though the file itself is perfectly valid.
            node = JsonNode.Parse(json.TrimStart('\uFEFF'));
        }
        catch (JsonException ex)
        {
            throw new SettingsFormatException($"The JSON could not be parsed: {ex.Message}", ex);
        }

        return node as JsonObject
            ?? throw new SettingsFormatException("The JSON document root must be an object.");
    }

    public static string Serialize(JsonObject root) => root.ToJsonString(IndentedOptions);

    /// <summary>
    /// Reads the node at <paramref name="path"/>; false when any segment on the way is missing or
    /// not an object. The returned node is still attached to <paramref name="root"/>.
    /// </summary>
    public static bool TryGetNode(JsonObject root, JsonPath path, out JsonNode? node)
    {
        node = null;
        if (!TryGetParent(root, path, out var parent, out _))
        {
            return false;
        }

        return parent.TryGetPropertyValue(path.LastKey, out node);
    }

    /// <summary>Sets the property at <paramref name="path"/>, creating intermediate objects as needed.</summary>
    public static bool SetValue(JsonObject root, JsonPath path, JsonNode? value)
    {
        var parent = GetOrCreateParent(root, path);
        if (parent.TryGetPropertyValue(path.LastKey, out var existing) && ToText(existing) == ToText(value))
        {
            return false;
        }

        parent[path.LastKey] = value?.DeepClone();
        return true;
    }

    /// <summary>
    /// Removes the property at <paramref name="path"/>. When <paramref name="pruneEmptyAncestors"/>
    /// is set, parent objects left empty by the removal are removed too (never the root).
    /// </summary>
    public static bool Remove(JsonObject root, JsonPath path, bool pruneEmptyAncestors = true)
    {
        if (!TryGetParent(root, path, out var parent, out var chain) || !parent.Remove(path.LastKey))
        {
            return false;
        }

        if (pruneEmptyAncestors)
        {
            PruneEmpty(chain);
        }

        return true;
    }

    /// <summary>
    /// Appends <paramref name="item"/> to the array at <paramref name="path"/>, creating the array
    /// and intermediate objects as needed. Unchanged if an equal element is already present.
    /// </summary>
    /// <exception cref="SettingsFormatException">A value on the path has an unexpected type.</exception>
    public static bool AddToArray(JsonObject root, JsonPath path, JsonNode item)
    {
        var parent = GetOrCreateParent(root, path);
        var array = GetOrCreateArray(parent, path);
        var itemText = ToText(item);
        if (array.Any(e => ToText(e) == itemText))
        {
            return false;
        }

        array.Add(item.DeepClone());
        return true;
    }

    /// <summary>
    /// Removes every element of the array at <paramref name="path"/> that satisfies
    /// <paramref name="match"/>; an emptied array (and then emptied ancestors) is removed when
    /// <paramref name="pruneEmptyAncestors"/> is set.
    /// </summary>
    /// <exception cref="SettingsFormatException">The value at <paramref name="path"/> is not an array.</exception>
    public static bool RemoveFromArray(JsonObject root, JsonPath path, Func<JsonNode?, bool> match, bool pruneEmptyAncestors = true)
    {
        if (!TryGetParent(root, path, out var parent, out var chain) || !parent.TryGetPropertyValue(path.LastKey, out var target) || target is null)
        {
            return false;
        }

        if (target is not JsonArray array)
        {
            throw new SettingsFormatException($"The value at '{path}' is not an array.");
        }

        var toRemove = array.Where(match).ToList();
        if (toRemove.Count == 0)
        {
            return false;
        }

        foreach (var entry in toRemove)
        {
            array.Remove(entry);
        }

        if (pruneEmptyAncestors && array.Count == 0)
        {
            parent.Remove(path.LastKey);
            PruneEmpty(chain);
        }

        return true;
    }

    /// <summary>
    /// Replaces the element at <paramref name="index"/> of the array at <paramref name="path"/>,
    /// provided it still equals <paramref name="expected"/>.
    /// </summary>
    /// <exception cref="SettingsConflictException">The element is missing or no longer equals <paramref name="expected"/>.</exception>
    /// <exception cref="SettingsFormatException">The value at <paramref name="path"/> is not an array.</exception>
    public static bool ReplaceInArray(JsonObject root, JsonPath path, int index, JsonNode expected, JsonNode replacement)
    {
        if (!TryGetParent(root, path, out var parent, out _) || !parent.TryGetPropertyValue(path.LastKey, out var target) || target is null)
        {
            throw new SettingsConflictException($"'{path}' no longer exists in the file.");
        }

        if (target is not JsonArray array)
        {
            throw new SettingsFormatException($"The value at '{path}' is not an array.");
        }

        if (index < 0 || index >= array.Count || ToText(array[index]) != ToText(expected))
        {
            throw new SettingsConflictException($"'{path}' changed in the file since it was shown.");
        }

        if (ToText(array[index]) == ToText(replacement))
        {
            return false;
        }

        array[index] = replacement.DeepClone();
        return true;
    }

    private static string ToText(JsonNode? node) => node?.ToJsonString(CompactOptions) ?? "null";

    private static JsonObject GetOrCreateParent(JsonObject root, JsonPath path)
    {
        var current = root;
        for (var i = 0; i < path.Keys.Count - 1; i++)
        {
            var key = path.Keys[i];
            if (!current.TryGetPropertyValue(key, out var next) || next is null)
            {
                next = new JsonObject();
                current[key] = next;
            }

            current = next as JsonObject
                ?? throw new SettingsFormatException($"The value at '{string.Join(".", path.Keys.Take(i + 1))}' is not an object.");
        }

        return current;
    }

    private static JsonArray GetOrCreateArray(JsonObject parent, JsonPath path)
    {
        if (!parent.TryGetPropertyValue(path.LastKey, out var target) || target is null)
        {
            target = new JsonArray();
            parent[path.LastKey] = target;
        }

        return target as JsonArray
            ?? throw new SettingsFormatException($"The value at '{path}' is not an array.");
    }

    // chain: each (parent, key) pair from the root down to the target's parent, used for pruning.
    private static bool TryGetParent(JsonObject root, JsonPath path, out JsonObject parent, out List<(JsonObject Parent, string Key)> chain)
    {
        chain = new List<(JsonObject, string)>(path.Keys.Count - 1);
        parent = root;
        for (var i = 0; i < path.Keys.Count - 1; i++)
        {
            if (parent[path.Keys[i]] is not JsonObject next)
            {
                return false;
            }

            chain.Add((parent, path.Keys[i]));
            parent = next;
        }

        return true;
    }

    private static void PruneEmpty(List<(JsonObject Parent, string Key)> chain)
    {
        for (var i = chain.Count - 1; i >= 0; i--)
        {
            var (parent, key) = chain[i];
            if (parent[key] is JsonObject { Count: 0 })
            {
                parent.Remove(key);
            }
            else
            {
                break;
            }
        }
    }
}
