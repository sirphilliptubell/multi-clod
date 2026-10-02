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
        set => this.SetField(ref this.prompt, value);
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

    /// <summary>Human-readable summary of this row's resolved-directory state, for a read-only grid column.</summary>
    internal string StatusText =>
        !this.HasResolvedDirectory ? "No directory set" :
        !this.DirectoryExists ? "Directory missing" :
        this.IsGitRepo ? "Git repository" :
        "Plain directory";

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
