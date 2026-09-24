using System.Collections.Generic;
using MultiClod.App.Costs;
using MultiClod.App.Theming;

namespace MultiClod.App.Persistence;

/// <summary>
/// The root of settings.json - user-configurable app preferences, shown/edited via
/// Settings\SettingsView and applied by MainWindow. New settings (e.g. a theme choice) get their
/// own property here alongside the rest. A record (rather than a plain class, like the rest of
/// this Persistence folder) so callers can use `with` to change one field of an otherwise-loaded
/// instance without hand-copying every other property along the way.
/// </summary>
public sealed record AppSettings
{
    /// <summary>
    /// App-wide color scheme - see Theming\ThemeManager for how this is applied.
    /// </summary>
    public AppTheme Theme { get; init; } = AppTheme.Dark;

    /// <summary>
    /// When true, Shift+Enter inserts a newline in a running session's terminal instead of Enter's
    /// normal submit behavior - a stand-in for Ctrl+Enter, which Claude Code also accepts for the
    /// same purpose. See TerminalContainer's NewlineOnShiftEnter for how this is actually applied.
    /// </summary>
    public bool UseShiftEnterForNewline { get; init; }

    /// <summary>
    /// Pre-fills the folder field of AddSessionDialog for a brand-new session under a Project (not
    /// one added from an existing session, which defaults to that session's own folder instead).
    /// Null/empty means "no default" - the dialog falls back to the user's profile folder.
    /// </summary>
    public string? DefaultRootFolder { get; init; }

    /// <summary>
    /// Pre-checks AddSessionDialog's "Create a git worktree" option for a brand-new session - the
    /// user can still uncheck it per-session. See Git\GitWorktree for what checking it actually
    /// does.
    /// </summary>
    public bool UseWorktreeByDefault { get; init; }

    /// <summary>
    /// The --permission-mode a brand-new session's `claude` process is launched with - see
    /// MainWindow.LaunchSession. Defaults to Manual (enum value 0), matching Claude Code's own
    /// safest-by-default behavior for a session nothing has configured yet.
    /// </summary>
    public ClaudePermissionMode DefaultPermissionMode { get; init; }

    /// <summary>
    /// Shows estimated Claude API cost badges next to session names (tree/tabs), in the Session Log
    /// window, and per transcript row - see Costs\CostDisplaySettings, the app-wide live-bindable
    /// flag this is pushed into. Defaults to true (on), unlike this file's other booleans, since
    /// cost visibility is the feature's whole point rather than an opt-in convenience.
    /// </summary>
    public bool ShowCosts { get; init; } = true;

    /// <summary>
    /// Passes CLAUDE_CODE_DISABLE_MOUSE=1 to a brand-new session's `claude` process - see
    /// MainWindow.LaunchSession. Claude Code's own TUI otherwise enables terminal mouse-reporting
    /// and auto-copies a dragged/double-clicked selection via an OSC 52 escape sequence, with no
    /// setting yet to opt out of just that (github.com/anthropics/claude-code/issues/60755) -
    /// disabling mouse-reporting entirely is the only lever available today, and it also gives up
    /// any other mouse interaction inside the CLI, so this defaults to off (false) rather than
    /// silently changing everyone's terminal behavior.
    /// </summary>
    public bool DisableMouseCopy { get; init; }

    /// <summary>
    /// Remaps Ctrl+Z to send Ctrl+_ instead, in every session's terminal - see
    /// TerminalContainer.RemapCtrlZForUndo. Claude Code's CLI reserves Ctrl+Z for Unix
    /// process-suspend (a no-op on Windows) and binds its own undo to Ctrl+_/Ctrl+Shift+-
    /// instead, so plain Ctrl+Z otherwise does nothing useful there. Defaults to true - unlike
    /// this file's other opt-in booleans, there's no real downside to remapping a key Windows
    /// sessions have no other use for.
    /// </summary>
    public bool RemapCtrlZForUndo { get; init; } = true;

    /// <summary>
    /// Whether deleting a session whose working directory is a linked git worktree also removes
    /// that worktree from disk - see MainWindow.OnDelete and WorktreeDeletionDialog, which mirrors
    /// this as the default state of its own "Delete worktree from disk" checkbox (overridable
    /// per-session there). Defaults to true, unlike UseWorktreeByDefault - creating a worktree is
    /// opt-in, but once one exists for a session, cleaning it up alongside that session is the
    /// least-surprising default.
    /// </summary>
    public bool DeleteWorktreesOnSessionDelete { get; init; } = true;

    /// <summary>
    /// Whether a dirty worktree (or one with a dirty submodule) can actually be deleted - see
    /// WorktreeDeletionDialog, which disables its own OK button rather than silently skipping the
    /// worktree removal. Only meaningful (and only shown enabled, in both Settings and the dialog)
    /// while <see cref="DeleteWorktreesOnSessionDelete"/> is also true. Defaults to true - deleting
    /// uncommitted work should require an explicit, per-session override, not just a stray click.
    /// </summary>
    public bool RequireCleanWorktreesBeforeDeletion { get; init; } = true;

    /// <summary>
    /// Skips WorktreeDeletionDialog entirely - and deletes the worktree along with the session -
    /// when it (and every submodule) turns out to already be clean at delete time. Only takes
    /// effect while both <see cref="DeleteWorktreesOnSessionDelete"/> and
    /// <see cref="RequireCleanWorktreesBeforeDeletion"/> are also true (see MainWindow.OnDelete's
    /// fast path) - there's no dialog moment left to represent this one once it applies, unlike the
    /// other two. Defaults to true - a clean worktree has nothing to review, so confirming it
    /// anyway is just friction.
    /// </summary>
    public bool AutoDeleteCleanWorktrees { get; init; } = true;

    /// <summary>
    /// Pre-checks AddSessionDialog's "Check out submodules" option once a worktree is being
    /// created for a brand-new session - the user can still uncheck it per-session. See
    /// Git\IGitWorktree.TryCheckoutSubmodules for what checking it actually does. Defaults to
    /// true, unlike <see cref="UseWorktreeByDefault"/> - once a user has opted into a worktree at
    /// all, a submodule-containing repo's submodules being missing on disk is a surprise, not a
    /// convenience.
    /// </summary>
    public bool CheckoutSubmodulesByDefault { get; init; } = true;

    /// <summary>
    /// Pre-checks AddSessionDialog's "...recursively" option, nested under
    /// <see cref="CheckoutSubmodulesByDefault"/> - only meaningful while that's also true. Defaults
    /// to true for the same reason.
    /// </summary>
    public bool CheckoutSubmodulesRecursivelyByDefault { get; init; } = true;

    /// <summary>
    /// Whether an Aggregate Repository (see LEXICON.md) gets special treatment in the delete-
    /// worktree safety check - see <see cref="Git.WorktreeRemovalModel.IsAggregateRepository"/>.
    /// Defaults to false; even once on, <see cref="AggregateRepositoryPatterns"/> still needs to
    /// actually match a repo for anything to change.
    /// </summary>
    public bool EnableAggregateRepositoryWorktreeHandling { get; init; }

    /// <summary>
    /// How many submodules a repo must have directly registered in its own .gitmodules to qualify
    /// as an Aggregate Repository - see <see cref="Git.WorktreeRemovalModel.IsAggregateRepository"/>.
    /// A value of 0 makes this check a no-op (matches on <see cref="AggregateRepositoryPatterns"/>
    /// alone). Defaults to 2.
    /// </summary>
    public int AggregateRepositoryMinimumSubmoduleCount { get; init; } = 2;

    /// <summary>
    /// Name patterns (one per entry, "*" wildcard, matched via
    /// <see cref="Git.AggregateRepositoryPatternMatcher"/>) a repo's name must match - resolved from
    /// its `origin` remote, falling back to its folder name - to qualify as an Aggregate Repository.
    /// Defaults to a single "*" entry, so turning on
    /// <see cref="EnableAggregateRepositoryWorktreeHandling"/> alone already activates the feature
    /// for every repo meeting <see cref="AggregateRepositoryMinimumSubmoduleCount"/> - narrowing to
    /// specific repos (e.g. "agg-*") is an opt-in refinement, not required to see any effect.
    /// </summary>
    public IReadOnlyList<string> AggregateRepositoryPatterns { get; init; } = ["*"];

    /// <summary>
    /// Default checked-state of WorktreeDeletionProgressWindow's own "Close automatically when
    /// finished" checkbox (overridable per-deletion there). Defaults to false - an unattended
    /// auto-close would otherwise hide a failed `git worktree remove` behind the message box that
    /// follows it, with no window left showing what was actually attempted.
    /// </summary>
    public bool AutoCloseWorktreeDeletionProgressWindow { get; init; }

    /// <summary>
    /// When true, every new worktree is created under <see cref="WorktreeRootFolder"/> instead of
    /// the per-repo ".worktrees" sibling folder - see
    /// <see cref="Git.GitWorktreeAdapter.ComputeWorktreePath"/>. Defaults to false, matching
    /// today's behavior.
    /// </summary>
    public bool UseWorktreeRootFolder { get; init; }

    /// <summary>
    /// The single folder every worktree is created under when <see cref="UseWorktreeRootFolder"/>
    /// is on, e.g. "C:\wt\my-repo.session-name" - see
    /// <see cref="Git.GitWorktreeAdapter.ComputeWorktreePath"/>. Null/empty while that toggle is
    /// off.
    /// </summary>
    public string? WorktreeRootFolder { get; init; }

    /// <summary>
    /// Shows a faded tree glyph next to a session's cost badge when its working directory is a
    /// linked git worktree - see Git\WorktreeGlyphDisplaySettings, the app-wide live-bindable flag
    /// this is pushed into. Defaults to true, matching ShowCosts, since it's a passive at-a-glance
    /// indicator rather than something that changes app behavior.
    /// </summary>
    public bool ShowWorktreeGlyph { get; init; } = true;

    /// <summary>
    /// The lowest ModelTier the session tree's model tier glyph bothers showing at all - see
    /// Costs\ModelTierGlyphDisplaySettings, the app-wide live-bindable value this is pushed into.
    /// Defaults to Opus, so a session that only ever used Haiku/Sonnet stays glyph-free.
    /// </summary>
    public ModelTier ModelTierGlyphMinimumTier { get; init; } = ModelTier.Opus;

    /// <summary>
    /// The model tier glyph's color for a Haiku-tier session - see
    /// Costs\ModelTierGlyphDisplaySettings. Defaults to green.
    /// </summary>
    public string ModelTierGlyphHaikuColorHex { get; init; } = "#3FB950";

    /// <summary>
    /// The model tier glyph's color for a Sonnet-tier session - see
    /// Costs\ModelTierGlyphDisplaySettings. Defaults to yellow.
    /// </summary>
    public string ModelTierGlyphSonnetColorHex { get; init; } = "#D9A93A";

    /// <summary>
    /// The model tier glyph's color for an Opus-tier session - see
    /// Costs\ModelTierGlyphDisplaySettings. Defaults to orange.
    /// </summary>
    public string ModelTierGlyphOpusColorHex { get; init; } = "#D08B2C";

    /// <summary>
    /// The model tier glyph's color for a Fable-tier session - see
    /// Costs\ModelTierGlyphDisplaySettings. Defaults to red.
    /// </summary>
    public string ModelTierGlyphFableColorHex { get; init; } = "#E5484D";
}
