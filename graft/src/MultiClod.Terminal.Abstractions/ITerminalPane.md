# src/MultiClod.Terminal.Abstractions/ITerminalPane.cs

- ITerminalPane · interface · L11-L34 — public interface ITerminalPane : IDisposable
- View · variable · L13-L13 — FrameworkElement View { get; }
- Title · variable · L15-L15 — string Title { set; }
- NewlineOnShiftEnter · variable · L21-L21 — bool NewlineOnShiftEnter { get; set; }
- RemapCtrlZForUndo · variable · L27-L27 — bool RemapCtrlZForUndo { get; set; }
- Attach · method · L29-L29 — void Attach(IPtyConnection connection);
- ApplyTheme · method · L31-L31 — void ApplyTheme(TerminalPaneTheme theme);
- Focus · method · L33-L33 — void Focus();
