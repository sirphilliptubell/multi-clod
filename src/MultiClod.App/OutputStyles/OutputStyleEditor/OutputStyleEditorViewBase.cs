using MultiClod.App.Frontmatter;

namespace MultiClod.App.OutputStyles.OutputStyleEditor;

/// <summary>
/// Closes <see cref="FrontmatterEditorViewBase{TFrontmatter}"/> over
/// <see cref="OutputStyleFrontmatter"/> so <see cref="OutputStyleEditorView"/>'s XAML root element
/// can name a concrete (non-generic) base type - WPF's markup compiler generates the code-behind
/// partial's base class from the root element's tag, and XAML can't reference an open generic
/// there.
/// </summary>
internal abstract class OutputStyleEditorViewBase : FrontmatterEditorViewBase<OutputStyleFrontmatter>
{
    protected OutputStyleEditorViewBase(FrontmatterDocumentShape<OutputStyleFrontmatter> shape, LeafNameValidator leafNameValidator)
        : base(shape, leafNameValidator)
    {
    }
}
