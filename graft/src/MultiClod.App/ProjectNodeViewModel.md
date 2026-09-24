# src/MultiClod.App/ProjectNodeViewModel.cs

- ProjectNodeViewModel · class · L8-L21 — public sealed class ProjectNodeViewModel : TreeNodeViewModel
- ProjectNodeViewModel · method · L12-L16 — public ProjectNodeViewModel(Guid id, string name)
- Id · variable · L18-L18 — public Guid Id { get; }
- IsUncategorized · variable · L20-L20 — public bool IsUncategorized => string.Equals(this.Name, UncategorizedName, StringComparison.OrdinalIgnoreCase);
