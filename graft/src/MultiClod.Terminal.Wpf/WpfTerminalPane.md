# src/MultiClod.Terminal.Wpf/WpfTerminalPane.cs

- WpfTerminalPane · class · L17-L177 — public sealed class WpfTerminalPane : ITerminalPane
- WpfTerminalPane · method · L52-L98 — public WpfTerminalPane()
- View · variable · L100-L100 — public FrameworkElement View => this.container;
- Title · variable · L102-L105 — public string Title
- NewlineOnShiftEnter · variable · L107-L111 — public bool NewlineOnShiftEnter
- RemapCtrlZForUndo · variable · L113-L117 — public bool RemapCtrlZForUndo
- Attach · method · L119-L123 — public void Attach(IPtyConnection connection)
- ApplyTheme · method · L125-L153 — public void ApplyTheme(TerminalPaneTheme theme)
- Focus · method · L155-L158 — public void Focus()
- Dispose · method · L160-L169 — public void Dispose()
- ToColorRef · method · L173-L176 — private static uint ToColorRef(Color color)
