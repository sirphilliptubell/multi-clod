# src/MultiClod.App/Persistence/WindowLayout.cs

- WindowLayout · class · L11-L41 — public sealed class WindowLayout
- Left · variable · L13-L13 — public double? Left { get; init; }
- Top · variable · L15-L15 — public double? Top { get; init; }
- Width · variable · L17-L17 — public double Width { get; init; } = 1000;
- Height · variable · L19-L19 — public double Height { get; init; } = 600;
- IsMaximized · variable · L21-L21 — public bool IsMaximized { get; init; }
- TreeColumnWidth · variable · L23-L23 — public double TreeColumnWidth { get; init; } = 220;
- SessionSubPanelHeight · variable · L28-L28 — public double SessionSubPanelHeight { get; init; } = 180;
- OpenSessionTabIds · variable · L33-L33 — public List<Guid> OpenSessionTabIds { get; init; } = new();
- RunningSessionTabIds · variable · L38-L38 — public List<Guid> RunningSessionTabIds { get; init; } = new();
- ActiveSessionTabId · variable · L40-L40 — public Guid? ActiveSessionTabId { get; init; }
