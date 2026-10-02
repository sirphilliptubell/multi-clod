namespace MultiClod.App.Deeplink;

/// <summary>
/// The project the user picked in the start-batch confirm dialog: either an existing project
/// (matched by name; "Uncategorized" is always offered, created on demand) or a new name that is
/// only created once Batch Start's Start Sessions succeeds.
/// </summary>
internal sealed record StartBatchProjectChoice(string? ExistingProjectName, string? NewProjectName)
{
    public static StartBatchProjectChoice Existing(string name) => new(name, null);

    public static StartBatchProjectChoice New(string name) => new(null, name);
}

/// <summary>Where the confirm dialog's project picker starts.</summary>
internal sealed record ProjectPickerState(string? SelectedExisting, bool IsNewProject, string NewProjectName);

/// <summary>
/// Pure rules for the confirm dialog's project picker (kept out of the window so they are unit
/// testable): which entry is preselected, and what the entry list contains. See the
/// "Confirm dialog and project choice" requirement in the url-protocols spec.
/// </summary>
internal static class StartBatchProjectPicker
{
    /// <summary>
    /// The existing-project entries to list: every project in the tree, plus "Uncategorized" when
    /// the tree does not currently have one (selecting it creates it on demand, the same way a
    /// from-here launch does).
    /// </summary>
    public static IReadOnlyList<string> BuildEntries(IEnumerable<string> existingProjectNames)
    {
        var entries = existingProjectNames.ToList();
        if (!entries.Any(n => string.Equals(n, ProjectNodeViewModel.UncategorizedName, StringComparison.OrdinalIgnoreCase)))
        {
            entries.Insert(0, ProjectNodeViewModel.UncategorizedName);
        }

        return entries;
    }

    /// <param name="entries">The list from <see cref="BuildEntries"/>.</param>
    /// <param name="requestedProject">The link's optional project= value.</param>
    /// <param name="selectedProjectName">The project owning whatever is selected in the tree, or null.</param>
    public static ProjectPickerState Initial(IReadOnlyList<string> entries, string? requestedProject, string? selectedProjectName)
    {
        if (requestedProject is not null)
        {
            var match = Find(entries, requestedProject);
            return match is not null
                ? new ProjectPickerState(match, false, string.Empty)
                : new ProjectPickerState(null, true, requestedProject);
        }

        var selected = selectedProjectName is null ? null : Find(entries, selectedProjectName);
        return new ProjectPickerState(selected ?? Find(entries, ProjectNodeViewModel.UncategorizedName), false, string.Empty);
    }

    private static string? Find(IReadOnlyList<string> entries, string name) =>
        entries.FirstOrDefault(e => string.Equals(e, name, StringComparison.OrdinalIgnoreCase));
}
