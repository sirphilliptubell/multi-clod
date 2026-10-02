# src/MultiClod.App/ClaudeSettings/Json/JsonPath.cs

- JsonPath · class · L8-L42 — internal sealed class JsonPath : IEquatable<JsonPath>
- JsonPath · method · L12-L20 — public JsonPath(params string[] keys)
- Keys · variable · L22-L22 — public IReadOnlyList<string> Keys => this.keys;
- LastKey · variable · L24-L24 — public string LastKey => this.keys[^1];
- ToString · method · L26-L26 — public override string ToString() => string.Join(".", this.keys);
- Equals · method · L28-L28 — public bool Equals(JsonPath? other) => other is not null && this.keys.SequenceEqual(other.keys);
- Equals · method · L30-L30 — public override bool Equals(object? obj) => obj is JsonPath other && this.Equals(other);
- GetHashCode · method · L32-L41 — public override int GetHashCode()
