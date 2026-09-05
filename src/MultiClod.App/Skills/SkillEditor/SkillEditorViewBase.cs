using MultiClod.App.Frontmatter;

namespace MultiClod.App.Skills.SkillEditor;

/// <summary>
/// Closes <see cref="FrontmatterEditorViewBase{TFrontmatter}"/> over <see cref="SkillFrontmatter"/>
/// so <see cref="SkillEditorView"/>'s XAML root element can name a concrete (non-generic) base
/// type - WPF's markup compiler generates the code-behind partial's base class from the root
/// element's tag, and XAML can't reference an open generic there.
/// </summary>
internal abstract class SkillEditorViewBase : FrontmatterEditorViewBase<SkillFrontmatter>
{
    protected SkillEditorViewBase(FrontmatterDocumentShape<SkillFrontmatter> shape, LeafNameValidator leafNameValidator)
        : base(shape, leafNameValidator)
    {
    }
}
