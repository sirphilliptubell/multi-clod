using System.IO;
using YamlDotNet.RepresentationModel;

namespace MultiClod.App.Frontmatter;

/// <summary>Mirrors e.g. <see cref="Skills.SkillFrontmatterYaml.TryParseBlock"/> - an `out` parameter rules out <see cref="Func{T,TResult}"/>.</summary>
internal delegate bool TryParseFrontmatterBlock<TFrontmatter>(string yamlBlock, out TFrontmatter? parsed)
    where TFrontmatter : FrontmatterMapping;

/// <summary>
/// Describes how a feature (Skills, Output Styles) lays its Markdown files out on disk - how to
/// build/decompose a full file path from/to a (root, leaf name) pair - plus how to construct and
/// default-initialize its curated <see cref="FrontmatterMapping"/> subclass, and how to
/// parse/serialize just its frontmatter block (no surrounding file content). A "leaf name" is the
/// one thing a user names per document (a skill's containing folder name, an output style's own
/// file name) and is the only layout detail <see cref="FrontmatterDocument{TFrontmatter}"/> treats
/// as feature-specific; everything else (Load/CreateNew/Save/SaveRaw semantics) is shared.
/// </summary>
internal sealed record FrontmatterDocumentShape<TFrontmatter>(
    Func<YamlMappingNode, TFrontmatter> Factory,
    Func<TFrontmatter> CreateEmptyFrontmatter,
    Func<string, string, string> ComposeFilePath,
    Func<string, (string Root, string LeafName)> DecomposeFilePath,
    Func<TFrontmatter, string> SerializeBlock,
    TryParseFrontmatterBlock<TFrontmatter> TryParseBlock)
    where TFrontmatter : FrontmatterMapping;

/// <summary>
/// A leaf name's (folder name for a skill, file name for an output style) sanitize-as-you-type and
/// validate-before-save rules - <see cref="Skills.SkillEditor.SkillFolderNameValidator"/> and
/// <see cref="OutputStyles.OutputStyleEditor.OutputStyleFileNameValidator"/> already share this
/// exact shape; this record lets <c>FrontmatterEditorViewBase</c> drive either without knowing
/// which.
/// </summary>
internal delegate bool TryValidateLeafName(string sanitizedName, string root, out string? error);

internal sealed record LeafNameValidator(Func<string, string> Sanitize, TryValidateLeafName TryValidate);

/// <summary>
/// The loaded/editable state behind a frontmatter+body editor view (Skills.SkillEditor.
/// SkillEditorView, OutputStyles.OutputStyleEditor.OutputStyleEditorView): a Markdown file's
/// frontmatter (as an ordered TFrontmatter mapping) plus its body text, and whether this is a
/// brand-new, not-yet-saved document (<see cref="IsNew"/>) or an existing one loaded from disk.
/// <see cref="Root"/> is the personal/project root a new document is created under and never
/// changes; <see cref="LeafName"/> is the one thing the user names on first save. Which layout
/// (one subfolder per item vs. one flat file per item) that pair maps to is entirely delegated to
/// the <see cref="FrontmatterDocumentShape{TFrontmatter}"/> passed to <see cref="Load"/>/
/// <see cref="CreateNew"/> - this type has no opinion of its own about directory structure.
/// </summary>
internal sealed class FrontmatterDocument<TFrontmatter>
    where TFrontmatter : FrontmatterMapping
{
    private readonly FrontmatterDocumentShape<TFrontmatter> shape;

    private FrontmatterDocument(string root, string leafName, bool isNew, TFrontmatter frontmatter, string body, string? rawFrontmatterBlock, FrontmatterDocumentShape<TFrontmatter> shape)
    {
        this.Root = root;
        this.LeafName = leafName;
        this.IsNew = isNew;
        this.Frontmatter = frontmatter;
        this.Body = body;
        this.RawFrontmatterBlock = rawFrontmatterBlock;
        this.shape = shape;
    }

    public string Root { get; }

    public string LeafName { get; private set; }

    public bool IsNew { get; private set; }

    public TFrontmatter Frontmatter { get; set; }

    public string Body { get; set; }

    /// <summary>
    /// Populated only when the file's frontmatter failed to parse as a YAML mapping (invalid YAML,
    /// or a non-mapping root) - the editor view falls back to a raw-text-only mode showing this
    /// verbatim rather than any value derived from <see cref="Frontmatter"/> (which is just an
    /// empty mapping in that case).
    /// </summary>
    public string? RawFrontmatterBlock { get; }

    public string FilePath => this.shape.ComposeFilePath(this.Root, this.LeafName);

    public static FrontmatterDocument<TFrontmatter> Load(string filePath, FrontmatterDocumentShape<TFrontmatter> shape)
    {
        var rawText = File.ReadAllText(filePath);
        var parsed = FrontmatterYaml.TryParse(rawText, shape.Factory, out var frontmatter, out var rawBlock, out var body);
        var (root, leafName) = shape.DecomposeFilePath(filePath);
        return new FrontmatterDocument<TFrontmatter>(
            root,
            leafName,
            isNew: false,
            frontmatter: parsed ? frontmatter! : shape.CreateEmptyFrontmatter(),
            body: body,
            rawFrontmatterBlock: parsed ? null : rawBlock,
            shape);
    }

    public static FrontmatterDocument<TFrontmatter> CreateNew(string root, FrontmatterDocumentShape<TFrontmatter> shape) =>
        new(root, leafName: string.Empty, isNew: true, shape.CreateEmptyFrontmatter(), body: string.Empty, rawFrontmatterBlock: null, shape);

    /// <summary>
    /// Writes frontmatter+body to disk. <paramref name="newLeafName"/> is required (and becomes
    /// <see cref="LeafName"/>) the first time a new document is saved; the caller (the editor view)
    /// is responsible for validating it first via its own folder/file-name validator - this method
    /// assumes it's already a valid, unique, sanitized name.
    /// </summary>
    public void Save(string? newLeafName = null) =>
        this.WriteToDisk(FrontmatterYaml.Serialize(this.Frontmatter, this.Body), newLeafName);

    /// <summary>
    /// Used only in the raw-text-only fallback mode (<see cref="RawFrontmatterBlock"/> is
    /// non-null): writes the two textareas' current text verbatim, bypassing
    /// <see cref="Frontmatter"/>/structural serialization entirely, since there's nothing
    /// structurally valid to re-emit from.
    /// </summary>
    public void SaveRaw(string frontmatterBlockText, string bodyText, string? newLeafName = null) =>
        this.WriteToDisk($"---\n{frontmatterBlockText}\n---\n{bodyText}", newLeafName);

    private void WriteToDisk(string fileContent, string? newLeafName)
    {
        if (this.IsNew)
        {
            this.LeafName = newLeafName!;
        }

        // Works for both a per-item subfolder (creates the item's own folder) and a flat-file root
        // (already exists, no-op) - the shape's ComposeFilePath is the only thing that knows which.
        var filePath = this.FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, fileContent);
        this.IsNew = false;
    }
}
