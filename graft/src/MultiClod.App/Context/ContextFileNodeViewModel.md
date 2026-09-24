# src/MultiClod.App/Context/ContextFileNodeViewModel.cs

- ContextFileState · enum · L9-L14 — internal enum ContextFileState
- ContextFileNodeViewModel · class · L23-L50 — internal sealed class ContextFileNodeViewModel : TreeNodeViewModel
- ContextFileNodeViewModel · method · L25-L31 — public ContextFileNodeViewModel(string resolvedPath, string? rawImportText, ContextFileState state)
- ResolvedPath · variable · L33-L33 — public string ResolvedPath { get; }
- RawImportText · variable · L36-L36 — public string? RawImportText { get; }
- State · variable · L38-L38 — public ContextFileState State { get; }
- IsMissing · variable · L40-L40 — public bool IsMissing => this.State == ContextFileState.Missing;
- IsCycle · variable · L42-L42 — public bool IsCycle => this.State == ContextFileState.Cycle;
- ToolTipText · variable · L44-L49 — public string ToolTipText => this.State switch
