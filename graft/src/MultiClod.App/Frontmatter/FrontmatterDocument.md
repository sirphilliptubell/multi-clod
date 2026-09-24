# src/MultiClod.App/Frontmatter/FrontmatterDocument.cs

- FrontmatterDocumentShape · class · L19-L26 — internal sealed record FrontmatterDocumentShape<TFrontmatter>(
- LeafNameValidator · class · L37-L37 — internal sealed record LeafNameValidator(Func<string, string> Sanitize, TryValidateLeafName TryValidate);
- FrontmatterDocument · class · L50-L136 — internal sealed class FrontmatterDocument<TFrontmatter>
- FrontmatterDocument · method · L55-L64 — private FrontmatterDocument(string root, string leafName, bool isNew, TFrontmatter frontmatter, string body, string? rawFrontmatterBlock, FrontmatterDocumentShape<TFrontmatter> shape)
- Root · variable · L66-L66 — public string Root { get; }
- LeafName · variable · L68-L68 — public string LeafName { get; private set; }
- IsNew · variable · L70-L70 — public bool IsNew { get; private set; }
- Frontmatter · variable · L72-L72 — public TFrontmatter Frontmatter { get; set; }
- Body · variable · L74-L74 — public string Body { get; set; }
- RawFrontmatterBlock · variable · L82-L82 — public string? RawFrontmatterBlock { get; }
- FilePath · variable · L84-L84 — public string FilePath => this.shape.ComposeFilePath(this.Root, this.LeafName);
- Load · method · L86-L99 — public static FrontmatterDocument<TFrontmatter> Load(string filePath, FrontmatterDocumentShape<TFrontmatter> shape)
- CreateNew · method · L101-L102 — public static FrontmatterDocument<TFrontmatter> CreateNew(string root, FrontmatterDocumentShape<TFrontmatter> shape) =>
- Save · method · L110-L111 — public void Save(string? newLeafName = null) =>
- SaveRaw · method · L119-L120 — public void SaveRaw(string frontmatterBlockText, string bodyText, string? newLeafName = null) =>
- WriteToDisk · method · L122-L135 — private void WriteToDisk(string fileContent, string? newLeafName)
