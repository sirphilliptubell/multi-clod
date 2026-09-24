# src/MultiClod.App/Frontmatter/FrontmatterYaml.cs

- FrontmatterYaml · class · L15-L159 — internal static class FrontmatterYaml
- TryParse · method · L24-L62 — public static bool TryParse<T>(string rawText, Func<YamlMappingNode, T> factory, out T? frontmatter, out string? rawFrontmatterBlock, out string body)
- TryParseBlock · method · L70-L92 — public static bool TryParseBlock<T>(string yamlBlock, Func<YamlMappingNode, T> factory, out T? frontmatter)
- ParseMapping · method · L98-L115 — private static YamlMappingNode? ParseMapping(string yamlBlock)
- Serialize · method · L122-L127 — public static string Serialize(FrontmatterMapping frontmatter, string body)
- SerializeBlock · method · L134-L138 — public static string SerializeBlock(FrontmatterMapping frontmatter)
- EmitMapping · method · L140-L158 — private static string EmitMapping(YamlMappingNode mapping)
