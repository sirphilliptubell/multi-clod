# src/MultiClod.App/Persistence/AppSettings.cs

- AppSettings · class · L13-L158 — public sealed record AppSettings
- Theme · variable · L18-L18 — public AppTheme Theme { get; init; } = AppTheme.Dark;
- UseShiftEnterForNewline · variable · L25-L25 — public bool UseShiftEnterForNewline { get; init; }
- DefaultRootFolder · variable · L32-L32 — public string? DefaultRootFolder { get; init; }
- UseWorktreeByDefault · variable · L39-L39 — public bool UseWorktreeByDefault { get; init; }
- DefaultPermissionMode · variable · L46-L46 — public ClaudePermissionMode DefaultPermissionMode { get; init; }
- ShowCosts · variable · L54-L54 — public bool ShowCosts { get; init; } = true;
- DisableMouseCopy · variable · L65-L65 — public bool DisableMouseCopy { get; init; }
- RemapCtrlZForUndo · variable · L75-L75 — public bool RemapCtrlZForUndo { get; init; } = true;
- DeleteWorktreesOnSessionDelete · variable · L85-L85 — public bool DeleteWorktreesOnSessionDelete { get; init; } = true;
- RequireCleanWorktreesBeforeDeletion · variable · L94-L94 — public bool RequireCleanWorktreesBeforeDeletion { get; init; } = true;
- AutoDeleteCleanWorktrees · variable · L105-L105 — public bool AutoDeleteCleanWorktrees { get; init; } = true;
- CheckoutSubmodulesByDefault · variable · L115-L115 — public bool CheckoutSubmodulesByDefault { get; init; } = true;
- CheckoutSubmodulesRecursivelyByDefault · variable · L122-L122 — public bool CheckoutSubmodulesRecursivelyByDefault { get; init; } = true;
- EnableAggregateRepositoryWorktreeHandling · variable · L130-L130 — public bool EnableAggregateRepositoryWorktreeHandling { get; init; }
- AggregateRepositoryMinimumSubmoduleCount · variable · L138-L138 — public int AggregateRepositoryMinimumSubmoduleCount { get; init; } = 2;
- AggregateRepositoryPatterns · variable · L149-L149 — public IReadOnlyList<string> AggregateRepositoryPatterns { get; init; } = ["*"];
- AutoCloseWorktreeDeletionProgressWindow · variable · L157-L157 — public bool AutoCloseWorktreeDeletionProgressWindow { get; init; }
