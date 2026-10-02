using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MultiClod.App.BatchStart;

/// <summary>
/// One editable grid row - seeded from a parsed <see cref="BatchStartParsedRow"/>, but every field
/// stays editable afterward (the loaded file is just a starting point). The non-editable
/// properties below (ResolvedDirectory onward) are recomputed by
/// <see cref="BatchStartPlanningModel"/> whenever anything upstream changes (this row's own
/// Directory, the window's default directory, or - once worktree support lands - the global
/// "use worktrees" toggle), never set directly by the grid.
/// </summary>
internal sealed class BatchStartRowViewModel : INotifyPropertyChanged
{
    private string sessionName = string.Empty;
    private string prompt = string.Empty;
    private string directory = string.Empty;
    private string fromBranch = string.Empty;
    private string toBranch = string.Empty;

    private string resolvedDirectory = string.Empty;
    private bool directoryExists;
    private bool isGitRepo;
    private string? repoRoot;
    private bool willCreateWorktree;
    private string effectiveFromBranch = string.Empty;
    private string effectiveToBranch = string.Empty;
    private bool toBranchExistsLocally;
    private string? fromBranchError;
    private IReadOnlyList<string> availableBranches = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    internal BatchStartRowViewModel(BatchStartParsedRow parsedRow)
    {
        this.sessionName = parsedRow.SessionName;
        this.prompt = parsedRow.Prompt;
        this.directory = parsedRow.Directory;
        this.fromBranch = parsedRow.FromBranch;
        this.toBranch = parsedRow.ToBranch;
    }

    public string SessionName
    {
        get => this.sessionName;
        set => this.SetField(ref this.sessionName, value);
    }

    public string Prompt
    {
        get => this.prompt;
        set => this.SetField(ref this.prompt, value, nameof(this.Prompt), nameof(this.PromptError));
    }

    public string Directory
    {
        get => this.directory;
        set => this.SetField(ref this.directory, value);
    }

    public string FromBranch
    {
        get => this.fromBranch;
        set => this.SetField(ref this.fromBranch, value);
    }

    public string ToBranch
    {
        get => this.toBranch;
        set => this.SetField(ref this.toBranch, value);
    }

    /// <summary>Directory (trimmed), or the window's default directory if this row's own is blank.</summary>
    internal string ResolvedDirectory
    {
        get => this.resolvedDirectory;
        set => this.SetField(ref this.resolvedDirectory, value, nameof(this.ResolvedDirectory), nameof(this.HasResolvedDirectory), nameof(this.StatusText));
    }

    internal bool HasResolvedDirectory => this.resolvedDirectory.Length > 0;

    internal bool DirectoryExists
    {
        get => this.directoryExists;
        set => this.SetField(ref this.directoryExists, value, nameof(this.DirectoryExists), nameof(this.StatusText));
    }

    internal bool IsGitRepo
    {
        get => this.isGitRepo;
        set => this.SetField(ref this.isGitRepo, value, nameof(this.IsGitRepo), nameof(this.StatusText));
    }

    internal string? RepoRoot
    {
        get => this.repoRoot;
        set => this.SetField(ref this.repoRoot, value);
    }

    /// <summary>IsGitRepo && the window's global "use worktrees" toggle is on.</summary>
    internal bool WillCreateWorktree
    {
        get => this.willCreateWorktree;
        set => this.SetField(ref this.willCreateWorktree, value, nameof(this.WillCreateWorktree), nameof(this.StatusText));
    }

    /// <summary>FromBranch if non-blank, else the repo's current checked-out branch.</summary>
    internal string EffectiveFromBranch
    {
        get => this.effectiveFromBranch;
        set => this.SetField(ref this.effectiveFromBranch, value);
    }

    /// <summary>ToBranch if non-blank, else EffectiveFromBranch.</summary>
    internal string EffectiveToBranch
    {
        get => this.effectiveToBranch;
        set => this.SetField(ref this.effectiveToBranch, value);
    }

    /// <summary>Whether EffectiveToBranch names an existing *local* branch - decides -b vs. reuse.</summary>
    internal bool ToBranchExistsLocally
    {
        get => this.toBranchExistsLocally;
        set => this.SetField(ref this.toBranchExistsLocally, value);
    }

    /// <summary>Non-null when a non-blank FromBranch doesn't exist in this row's repo and a worktree would be created - blocks the whole batch.</summary>
    internal string? FromBranchError
    {
        get => this.fromBranchError;
        set => this.SetField(ref this.fromBranchError, value, nameof(this.FromBranchError), nameof(this.StatusText));
    }

    /// <summary>This row's repo's branches (local + remote-only) - backs the From/To BranchPickerControl cells.</summary>
    internal IReadOnlyList<string> AvailableBranches
    {
        get => this.availableBranches;
        set => this.SetField(ref this.availableBranches, value);
    }

    /// <summary>
    /// Non-null when Prompt contains a literal double-quote - CommandLineArgumentEscaper rejects
    /// that outright (see its own remarks), so this is surfaced as a row error here instead of
    /// letting that throw reach the user as an unhandled exception at launch time. Blocks the
    /// whole batch, same as FromBranchError.
    /// </summary>
    internal string? PromptError => this.prompt.Contains('"')
        ? $"\"{this.SessionName}\": Prompt cannot contain a double-quote character."
        : null;

    /// <summary>Human-readable summary of this row's resolved state, for a read-only grid column.</summary>
    internal string StatusText =>
        !this.HasResolvedDirectory ? "No directory set" :
        !this.DirectoryExists ? "Directory missing" :
        !this.IsGitRepo ? "Plain directory" :
        !this.WillCreateWorktree ? "Git repo (worktrees off)" :
        this.FromBranchError is not null ? "Invalid From Branch" :
        "Will create worktree";

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null, params string[] alsoNotify)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        foreach (var other in alsoNotify)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(other));
        }
    }
}
