namespace MultiClod.App.ClaudeSettings.Json;

/// <summary>
/// A path from a JSON document's root object to a nested property, e.g. <c>autoMode</c> → <c>allow</c>.
/// Each segment is a property name; names may contain any character, including dots. Trimmed from the
/// Greenshades <c>JsonPath</c>.
/// </summary>
internal sealed class JsonPath : IEquatable<JsonPath>
{
    private readonly string[] keys;

    public JsonPath(params string[] keys)
    {
        if (keys is null || keys.Length == 0)
        {
            throw new ArgumentException("A JSON path requires at least one key.", nameof(keys));
        }

        this.keys = (string[])keys.Clone();
    }

    public IReadOnlyList<string> Keys => this.keys;

    public string LastKey => this.keys[^1];

    public override string ToString() => string.Join(".", this.keys);

    public bool Equals(JsonPath? other) => other is not null && this.keys.SequenceEqual(other.keys);

    public override bool Equals(object? obj) => obj is JsonPath other && this.Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var key in this.keys)
        {
            hash.Add(key);
        }

        return hash.ToHashCode();
    }
}
