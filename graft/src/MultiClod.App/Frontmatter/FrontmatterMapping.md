# src/MultiClod.App/Frontmatter/FrontmatterMapping.cs

- FrontmatterMapping · class · L14-L140 — internal class FrontmatterMapping
- FrontmatterMapping · method · L21-L24 — internal FrontmatterMapping(YamlMappingNode mapping)
- Mapping · variable · L26-L26 — internal YamlMappingNode Mapping { get; }
- GetString · method · L28-L29 — internal string? GetString(string key) =>
- GetBool · method · L31-L45 — internal bool GetBool(string key, bool defaultValue)
- GetListOrString · method · L49-L67 — internal IReadOnlyList<string> GetListOrString(string key)
- SetListOrString · method · L69-L82 — internal void SetListOrString(string key, IReadOnlyList<string> values, int flatStringMaxItemCount = DefaultFlatStringMaxItemCount)
- SetOrRemoveScalar · method · L84-L93 — internal void SetOrRemoveScalar(string key, string? value)
- SetOrReplace · method · L95-L112 — private void SetOrReplace(string key, YamlNode value)
- RemoveKey · method · L114-L121 — private void RemoveKey(string key)
- TryFindValue · method · L123-L134 — private bool TryFindValue(string key, out YamlNode value)
- FindKeyNode · method · L136-L139 — private YamlScalarNode? FindKeyNode(string key) =>
