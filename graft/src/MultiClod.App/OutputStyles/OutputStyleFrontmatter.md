# src/MultiClod.App/OutputStyles/OutputStyleFrontmatter.cs

- OutputStyleFrontmatter · class · L14-L40 — internal sealed class OutputStyleFrontmatter : FrontmatterMapping
- OutputStyleFrontmatter · method · L21-L24 — internal OutputStyleFrontmatter(YamlMappingNode mapping)
- CreateEmpty · method · L26-L26 — internal static OutputStyleFrontmatter CreateEmpty() => new(new YamlMappingNode());
- Name · variable · L28-L28 — internal string? Name => this.GetString(NameKey);
- Description · variable · L30-L30 — internal string? Description => this.GetString(DescriptionKey);
- KeepCodingInstructions · variable · L32-L32 — internal bool KeepCodingInstructions => this.GetBool(KeepCodingInstructionsKey, defaultValue: false);
- SetName · method · L34-L34 — internal void SetName(string? value) => this.SetOrRemoveScalar(NameKey, value);
- SetDescription · method · L36-L36 — internal void SetDescription(string? value) => this.SetOrRemoveScalar(DescriptionKey, value);
- SetKeepCodingInstructions · method · L38-L39 — internal void SetKeepCodingInstructions(bool value) =>
