# src/MultiClod.App/SessionLog/Tree/BoxNode.cs

- BoxKind · enum · L13-L18 — public enum BoxKind
- BoxNode · class · L27-L82 — public sealed class BoxNode : INotifyPropertyChanged
- BoxNode · method · L31-L38 — public BoxNode(Rendering.TranscriptRowViewModel rowVm, BoxKind kind, AgentNode owner, int sourceLineOrdinal, string? toolUseId)
- RowVm · variable · L42-L42 — public Rendering.TranscriptRowViewModel RowVm { get; }
- Kind · variable · L44-L44 — public BoxKind Kind { get; }
- Owner · variable · L46-L46 — public AgentNode Owner { get; }
- SourceLineOrdinal · variable · L51-L51 — public int SourceLineOrdinal { get; }
- ToolUseId · variable · L55-L55 — public string? ToolUseId { get; }
- LinkedChild · variable · L58-L58 — public AgentNode? LinkedChild { get; internal set; }
- Column · variable · L60-L60 — public int Column { get; internal set; }
- Row · variable · L62-L62 — public int Row { get; internal set; }
- X · variable · L64-L64 — public double X { get; internal set; }
- Y · variable · L66-L66 — public double Y { get; internal set; }
- IsSelected · variable · L68-L81 — public bool IsSelected
