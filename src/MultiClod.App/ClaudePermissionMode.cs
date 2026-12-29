namespace MultiClod.App;

// Mirrors the modes Claude Code itself cycles through via Shift+Tab inside a running session -
// this only controls which one a brand-new session (see MainWindow.LaunchSession) starts in via
// --permission-mode, not anything a user does with Shift+Tab afterwards. ClaudeDefault is first (so
// it's the enum's default(T) / AppSettings' unset value) and passes no flag at all, leaving the
// choice to Claude Code itself (its own settings, or its built-in default - currently Auto on
// recent versions). The rest must match `claude --help`'s --permission-mode choices exactly
// ("manual", "auto", "acceptEdits", "plan", "bypassPermissions") - see the mapping in
// MainWindow.LaunchSession. Persisted by name, so adding a member never reinterprets saved values.
public enum ClaudePermissionMode
{
    ClaudeDefault,
    Manual,
    Auto,
    AcceptEdits,
    Plan,
    BypassPermissions,
}
