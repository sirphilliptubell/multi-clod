using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using MultiClod.App.Persistence;
using MultiClod.App.Provisioning;
using MultiClod.App.Validation;

namespace MultiClod.App;

/// <summary>
/// Pure orchestration over the Project/Session tree: mapping to/from SessionStore's DTOs,
/// mutation (add/rename/delete), project-name uniqueness, and the Uncategorized pseudo-project's
/// lifecycle. Knows nothing about the WPF visual tree (SessionViewHost/Pane.View) - MainWindow
/// owns that, since it's inherently tied to the live ISessionHost/Pane instances this class never
/// touches.
/// </summary>
public sealed class SessionTreeController
{
    private readonly SessionStore store;

    public SessionTreeController(SessionStore store)
    {
        this.store = store;
    }

    public ObservableCollection<TreeNodeViewModel> RootNodes { get; } = new();

    public void Load()
    {
        var file = this.store.Load();
        var recordsById = file.Sessions.ToDictionary(s => s.Id);

        this.RootNodes.Clear();
        foreach (var node in file.Hierarchy)
        {
            var viewModel = BuildViewModel(node, recordsById, parent: null);
            if (viewModel is not null)
            {
                this.RootNodes.Add(viewModel);
            }
        }

        foreach (var session in this.AllSessionNodes())
        {
            // A session still InProgress here means the app closed (or crashed) mid-checkout -
            // the background job that would have finished it died with the old process (see
            // SessionProvisioningService's remarks on not surviving a full app restart). Surface it
            // the same way a job that failed while the app stayed open would: as the non-blocking
            // submodule-checkout warning if the worktree directory genuinely exists, otherwise fall
            // through to the ordinary WorkingDirectoryMissing problem below.
            if (session.ProvisioningState == SessionProvisioningState.InProgress)
            {
                session.ProvisioningState = Directory.Exists(session.WorkingDirectory)
                    ? SessionProvisioningState.SubmoduleCheckoutFailed
                    : SessionProvisioningState.None;
            }

            session.ValidationProblem = SessionValidator.Validate(session);
        }
    }

    /// <summary>
    /// Re-runs validation for a single node right before an actual launch attempt, in case its
    /// working directory or claude project data changed since the app started (or since it was
    /// last checked).
    /// </summary>
    public void RevalidateBeforeLaunch(SessionNodeViewModel node)
    {
        node.ValidationProblem = SessionValidator.Validate(node);
    }

    public void ScheduleSave()
    {
        this.store.ScheduleSave(this.BuildSnapshot());
    }

    public void Flush()
    {
        this.store.Flush();
    }

    public ProjectNodeViewModel AddProject(string name)
    {
        var project = new ProjectNodeViewModel(Guid.NewGuid(), name);
        this.RootNodes.Add(project);
        this.ScheduleSave();
        return project;
    }

    public SessionNodeViewModel AddSession(TreeNodeViewModel parent, string name, string workingDirectory)
    {
        var session = new SessionNodeViewModel(Guid.NewGuid(), Guid.NewGuid(), name, workingDirectory, hasBeenStarted: false)
        {
            Parent = parent,
        };
        AddChildKeepingArchiveLast(parent, session);
        this.ScheduleSave();
        return session;
    }

    /// <summary>
    /// Adds a session for a worktree that hasn't been created yet - workingDirectory is the
    /// deterministic path SessionProvisioningService is about to `git worktree add` into (see
    /// IWorktreeManager.ComputeWorktreePath), not yet an existing folder. Added to the tree, and
    /// persisted, immediately - before any git command runs - so it's visible (greyed out, via
    /// IsProvisioning) for the whole checkout, not just once it succeeds.
    /// </summary>
    public SessionNodeViewModel AddProvisioningSession(TreeNodeViewModel parent, string name, string workingDirectory, string logPath, bool checkoutRecursive)
    {
        var session = new SessionNodeViewModel(
            Guid.NewGuid(),
            Guid.NewGuid(),
            name,
            workingDirectory,
            hasBeenStarted: false,
            provisioningState: SessionProvisioningState.InProgress,
            provisioningLogPath: logPath,
            provisioningCheckoutRecursive: checkoutRecursive)
        {
            Parent = parent,
        };
        AddChildKeepingArchiveLast(parent, session);
        this.ScheduleSave();
        return session;
    }

    /// <summary>
    /// Clears Provisioning once SessionProvisioningService's job finishes - succeeded means both
    /// `worktree add` and (if requested) `submodule update` completed, so there's nothing left to
    /// warn about and the retained log is no longer needed.
    /// </summary>
    public void MarkProvisioningSucceeded(SessionNodeViewModel session)
    {
        session.ProvisioningState = SessionProvisioningState.None;
        session.ProvisioningLogPath = null;
        session.RecordProvisioningOutcome(succeeded: true);
        session.ValidationProblem = SessionValidator.Validate(session);
        this.ScheduleSave();
    }

    /// <summary>
    /// worktreeCreated distinguishes the two failure severities SessionProvisioningState
    /// deliberately doesn't model separately (see its remarks): a submodule-checkout failure
    /// (worktree exists) becomes the non-blocking SubmoduleCheckoutFailed warning; a worktree-add
    /// failure (nothing exists) resets to None and is reported by ordinary validation instead as
    /// WorkingDirectoryMissing - session.ProvisioningLogPath stays set either way so the log
    /// explaining what happened is still reachable.
    /// </summary>
    /// <summary>
    /// Moves a SubmoduleCheckoutFailed session back to InProgress against a fresh log path -
    /// "Retry Submodule Checkout" - see MainWindow.OnRetrySubmoduleCheckout, the only caller.
    /// </summary>
    public void StartSubmoduleRetry(SessionNodeViewModel session, string newLogPath)
    {
        session.ProvisioningLogPath = newLogPath;
        session.ProvisioningState = SessionProvisioningState.InProgress;
        this.ScheduleSave();
    }

    public void MarkProvisioningFailed(SessionNodeViewModel session, bool worktreeCreated)
    {
        session.ProvisioningState = worktreeCreated ? SessionProvisioningState.SubmoduleCheckoutFailed : SessionProvisioningState.None;
        session.RecordProvisioningOutcome(succeeded: false);
        session.ValidationProblem = SessionValidator.Validate(session);
        this.ScheduleSave();
    }

    /// <summary>
    /// Adds a session for a Claude conversation that already exists on disk (found via
    /// ImportSessionWindow's search), rather than a brand-new one. Unlike <see cref="AddSession"/>,
    /// the caller supplies the real <paramref name="claudeSessionId"/> and this always sets
    /// <c>hasBeenStarted: true</c>, so the very next launch passes --resume instead of
    /// --session-id (see MainWindow.LaunchSession) and reattaches the existing conversation.
    /// </summary>
    public SessionNodeViewModel ImportSession(TreeNodeViewModel parent, string name, string workingDirectory, Guid claudeSessionId)
    {
        var session = new SessionNodeViewModel(Guid.NewGuid(), claudeSessionId, name, workingDirectory, hasBeenStarted: true)
        {
            Parent = parent,
        };
        AddChildKeepingArchiveLast(parent, session);
        this.ScheduleSave();
        return session;
    }

    // A project's Archive always stays its last child, so a new live session goes in just before it.
    private static void AddChildKeepingArchiveLast(TreeNodeViewModel parent, TreeNodeViewModel child)
    {
        var index = parent.Children.Count;
        if (parent.Children.LastOrDefault() is ArchiveNodeViewModel)
        {
            index--;
        }

        parent.Children.Insert(index, child);
    }

    /// <summary>
    /// The project an archive request for <paramref name="node"/> files into: its nearest project
    /// ancestor, or null if there is none or the node already sits in an Archive.
    /// </summary>
    public static ProjectNodeViewModel? FindArchiveProject(TreeNodeViewModel node)
    {
        if (ArchiveNodeViewModel.IsInsideArchive(node))
        {
            return null;
        }

        var current = node.Parent;
        while (current is not null and not ProjectNodeViewModel)
        {
            current = current.Parent;
        }

        return current as ProjectNodeViewModel;
    }

    /// <summary>
    /// Moves <paramref name="node"/> (which must have no children - the Archive is flat) into its project's Archive,
    /// creating the Archive first if the project has none. Returns the move so the caller can push
    /// it on the undo stack; stopping the sessions is the caller's job (it owns the live hosts).
    /// </summary>
    public Undo.MoveTreeEdit ArchiveSession(TreeNodeViewModel node, ProjectNodeViewModel project)
    {
        var archive = project.Children.OfType<ArchiveNodeViewModel>().FirstOrDefault();
        if (archive is null)
        {
            archive = new ArchiveNodeViewModel { Parent = project };
            project.Children.Add(archive);
        }

        return Undo.MoveTreeEdit.Apply(this, node, archive, archive.Children.Count);
    }

    public void Rename(TreeNodeViewModel node, string newName)
    {
        node.Name = newName;
        this.ScheduleSave();
    }

    public bool TryDelete(TreeNodeViewModel node, out string? error)
    {
        if (node.Children.Count > 0)
        {
            var kind = node switch { ProjectNodeViewModel => "project", ArchiveNodeViewModel => "archive", _ => "session" };
            error = $"Cannot delete this {kind} - it still contains {node.Children.Count} item(s). Remove them first.";
            return false;
        }

        var siblings = node.Parent?.Children ?? this.RootNodes;
        siblings.Remove(node);

        // Deleting a session may have just emptied Uncategorized.
        this.RemoveUncategorizedIfEmpty(node.Parent);
        this.RemoveArchiveIfEmpty(node.Parent);

        this.ScheduleSave();
        error = null;
        return true;
    }

    public string? ValidateProjectName(string candidateName, ProjectNodeViewModel? excludingSelf)
    {
        var trimmed = candidateName.Trim();
        if (trimmed.Length == 0)
        {
            return "Project name cannot be empty.";
        }

        var reserved = string.Equals(trimmed, ProjectNodeViewModel.UncategorizedName, StringComparison.OrdinalIgnoreCase);
        var collides = this.RootNodes.OfType<ProjectNodeViewModel>()
            .Any(p => !ReferenceEquals(p, excludingSelf) && string.Equals(p.Name, trimmed, StringComparison.OrdinalIgnoreCase));

        return reserved || collides ? $"A project named \"{trimmed}\" already exists." : null;
    }

    /// <summary>
    /// Not called from any Phase 01 UI path yet - Phase 01's context menu never offers "add a
    /// session at the tree root", so the only real trigger is Phase 02's drag-drop onto the empty
    /// area below the tree. Implemented now (and exercised defensively by <see cref="TryDelete"/>)
    /// so it's correct and self-healing from day one rather than bolted on later.
    /// </summary>
    public ProjectNodeViewModel GetOrCreateUncategorized()
    {
        var existing = this.RootNodes.OfType<ProjectNodeViewModel>().FirstOrDefault(p => p.IsUncategorized);
        if (existing is not null)
        {
            return existing;
        }

        var uncategorized = new ProjectNodeViewModel(Guid.NewGuid(), ProjectNodeViewModel.UncategorizedName);
        this.RootNodes.Insert(0, uncategorized); // always sorts first when present
        return uncategorized;
    }

    /// <summary>An Archive with nothing left in it disappears; ArchiveSession brings it back on demand.</summary>
    public void RemoveArchiveIfEmpty(TreeNodeViewModel? node)
    {
        if (node is ArchiveNodeViewModel { Children.Count: 0, Parent: { } project })
        {
            project.Children.Remove(node);
        }
    }

    /// <summary>
    /// Undo/redo counterpart of <see cref="RemoveArchiveIfEmpty"/>: puts a vanished Archive back as
    /// its project's last child before something is moved/restored into it.
    /// </summary>
    public void EnsureArchivePresentIfNeeded(TreeNodeViewModel? parent)
    {
        if (parent is ArchiveNodeViewModel { Parent: { } project } archive && !project.Children.Contains(archive))
        {
            project.Children.Add(archive);
        }
    }

    public void RemoveUncategorizedIfEmpty(TreeNodeViewModel? node)
    {
        if (node is ProjectNodeViewModel { IsUncategorized: true, Children.Count: 0 })
        {
            this.RootNodes.Remove(node);
        }
    }

    /// <summary>
    /// Undoing a move/delete that put a node back under the Uncategorized pseudo-project needs
    /// that project to exist first - it may have been auto-removed by <see cref="RemoveUncategorizedIfEmpty"/>
    /// the moment the original move/delete emptied it. Re-adds it (same index-0 convention as
    /// <see cref="GetOrCreateUncategorized"/>) only when it's actually missing.
    /// </summary>
    public void EnsureUncategorizedPresent(ProjectNodeViewModel uncategorized)
    {
        if (!this.RootNodes.Contains(uncategorized))
        {
            this.RootNodes.Insert(0, uncategorized);
        }
    }

    /// <summary>
    /// Same as <see cref="EnsureUncategorizedPresent"/>, but for callers (move/delete undo) that
    /// only have "the parent a node used to sit under" rather than a known Uncategorized reference -
    /// a no-op unless that parent actually is the Uncategorized pseudo-project.
    /// </summary>
    public void EnsureUncategorizedPresentIfNeeded(TreeNodeViewModel? parent)
    {
        if (parent is ProjectNodeViewModel { IsUncategorized: true } uncategorized)
        {
            this.EnsureUncategorizedPresent(uncategorized);
        }
    }

    /// <summary>
    /// Removes <paramref name="node"/> from wherever it currently sits and inserts it as a child
    /// of <paramref name="newParent"/> (or at the tree's root if null) at <paramref name="index"/>,
    /// clamped to the resulting collection's bounds. Used for both reparenting and same-parent
    /// reordering (drag-drop's own caller resolves the target index before removal, since removing
    /// first shifts indices within the same collection). Callers are responsible for checking
    /// <see cref="WouldCreateCycle"/> first - this method does not defend against producing one.
    /// Also owns the Uncategorized pseudo-project's resurrect/vanish bookkeeping (resurrecting
    /// <paramref name="newParent"/> if a prior move/delete auto-removed it, vanishing the old
    /// parent if this move just emptied it), so callers - including undo/redo - can't forget it.
    /// </summary>
    public void MoveTo(TreeNodeViewModel node, TreeNodeViewModel? newParent, int index)
    {
        this.EnsureUncategorizedPresentIfNeeded(newParent);
        this.EnsureArchivePresentIfNeeded(newParent);

        var oldParent = node.Parent;
        var oldSiblings = oldParent?.Children ?? this.RootNodes;
        oldSiblings.Remove(node);

        var newSiblings = newParent?.Children ?? this.RootNodes;
        var maxIndex = newSiblings.Count;
        if (node is not ArchiveNodeViewModel && newParent is ProjectNodeViewModel && newSiblings.LastOrDefault() is ArchiveNodeViewModel)
        {
            maxIndex--; // keep the project's Archive last
        }

        newSiblings.Insert(Math.Clamp(index, 0, maxIndex), node);
        node.Parent = newParent;

        this.RemoveUncategorizedIfEmpty(oldParent);
        this.RemoveArchiveIfEmpty(oldParent);
    }

    /// <summary>
    /// True if moving <paramref name="dragged"/> to become a descendant of <paramref name="dropTarget"/>
    /// would create a cycle - i.e. dropTarget is dragged itself, or already sits somewhere beneath
    /// it. Walks up from dropTarget through Parent pointers, which also naturally covers "drop onto
    /// self" (found on the very first step).
    /// </summary>
    public static bool WouldCreateCycle(TreeNodeViewModel dragged, TreeNodeViewModel dropTarget)
    {
        for (var current = dropTarget; current is not null; current = current.Parent)
        {
            if (ReferenceEquals(current, dragged))
            {
                return true;
            }
        }

        return false;
    }

    public IEnumerable<SessionNodeViewModel> AllSessionNodes()
    {
        return this.RootNodes.SelectMany(Descendants).OfType<SessionNodeViewModel>();
    }

    private static IEnumerable<TreeNodeViewModel> Descendants(TreeNodeViewModel node)
    {
        yield return node;
        foreach (var child in node.Children)
        {
            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }

    private static TreeNodeViewModel? BuildViewModel(HierarchyNode node, Dictionary<Guid, SessionRecord> recordsById, TreeNodeViewModel? parent)
    {
        TreeNodeViewModel? viewModel = node switch
        {
            ProjectHierarchyNode project => new ProjectNodeViewModel(project.Id, project.Name),
            ArchiveHierarchyNode => new ArchiveNodeViewModel(),
            SessionHierarchyNode session when recordsById.TryGetValue(session.SessionId, out var record) =>
                new SessionNodeViewModel(
                    record.Id,
                    record.ClaudeSessionId,
                    record.Name,
                    record.WorkingDirectory,
                    record.HasBeenStarted,
                    record.DetectedTitle,
                    record.LastActivity,
                    record.ProvisioningState,
                    record.ProvisioningLogPath,
                    record.ProvisioningCheckoutRecursive),

            // A session hierarchy entry with no matching record means hand-edited/corrupt JSON -
            // drop just that entry rather than fail the whole load.
            _ => null,
        };

        if (viewModel is null)
        {
            return null;
        }

        // Every project/session starts expanded on load so the user sees the full tree immediately
        // instead of having to click each node open.
        // The Archive is the exception: it always loads collapsed.
        viewModel.IsExpanded = viewModel is not ArchiveNodeViewModel;
        viewModel.Parent = parent;
        foreach (var childNode in node.Children)
        {
            var child = BuildViewModel(childNode, recordsById, viewModel);
            if (child is not null)
            {
                viewModel.Children.Add(child);
            }
        }

        // An Archive left empty (hand-edited file, or its last session's record went missing) is dropped.
        return viewModel is ArchiveNodeViewModel { Children.Count: 0 } ? null : viewModel;
    }

    private SessionsFile BuildSnapshot()
    {
        var file = new SessionsFile();
        foreach (var root in this.RootNodes)
        {
            file.Hierarchy.Add(BuildHierarchyNode(root, file.Sessions));
        }

        return file;
    }

    private static HierarchyNode BuildHierarchyNode(TreeNodeViewModel node, List<SessionRecord> sessions)
    {
        HierarchyNode hierarchyNode = node switch
        {
            ProjectNodeViewModel project => new ProjectHierarchyNode { Id = project.Id, Name = project.Name },
            ArchiveNodeViewModel => new ArchiveHierarchyNode(),
            SessionNodeViewModel session => BuildSessionHierarchyNode(session, sessions),
            _ => throw new InvalidOperationException($"Unknown tree node type: {node.GetType()}"),
        };

        foreach (var child in node.Children)
        {
            hierarchyNode.Children.Add(BuildHierarchyNode(child, sessions));
        }

        return hierarchyNode;
    }

    private static SessionHierarchyNode BuildSessionHierarchyNode(SessionNodeViewModel session, List<SessionRecord> sessions)
    {
        sessions.Add(new SessionRecord
        {
            Id = session.Id,
            ClaudeSessionId = session.ClaudeSessionId,
            Name = session.Name,
            WorkingDirectory = session.WorkingDirectory,
            HasBeenStarted = session.HasBeenStarted,
            DetectedTitle = session.DetectedTitle,
            LastActivity = session.LastActivity,
            ProvisioningState = session.ProvisioningState,
            ProvisioningLogPath = session.ProvisioningLogPath,
            ProvisioningCheckoutRecursive = session.ProvisioningCheckoutRecursive,
        });

        return new SessionHierarchyNode { SessionId = session.Id };
    }
}
