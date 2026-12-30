namespace MultiClod.App.Settings;

/// <summary>
/// What the filter needs to know about one setting. <paramref name="DependsOn"/> is the
/// <paramref name="Id"/> of the setting that has to be on for this one to be available.
/// </summary>
internal sealed record SettingsFilterItem(string Id, string Category, string Text, string? DependsOn = null);

/// <summary>
/// Which categories to list, which of them is selected (null while a search shows all of its
/// results), and the ids of the settings to show.
/// </summary>
internal sealed record SettingsFilterResult(IReadOnlyList<string> Categories, string? SelectedCategory, IReadOnlySet<string> VisibleIds);

/// <summary>Decides what a settings page shows for a search and a selected category.</summary>
internal static class SettingsFilter
{
    public static bool IsSearch(string search) => !string.IsNullOrWhiteSpace(search);

    /// <summary>
    /// Without a search, shows the selected category (the first one if there is none). With one,
    /// shows every match, or only those in the selected category if it has any.
    /// </summary>
    public static SettingsFilterResult Apply(IReadOnlyList<SettingsFilterItem> items, string search, string? selectedCategory)
    {
        var found = IsSearch(search) ? FindMatches(items, search) : items;
        var categories = found.Select(item => item.Category).Distinct().ToList();
        var selected = selectedCategory is not null && categories.Contains(selectedCategory)
            ? selectedCategory
            : IsSearch(search) ? null : categories.FirstOrDefault();
        var visible = found.Where(item => selected is null || item.Category == selected).Select(item => item.Id).ToHashSet();
        return new SettingsFilterResult(categories, selected, visible);
    }

    private static IReadOnlyList<SettingsFilterItem> FindMatches(IReadOnlyList<SettingsFilterItem> items, string search)
    {
        var words = search.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var byId = items.ToDictionary(item => item.Id);
        var ids = new HashSet<string>();
        foreach (var match in items.Where(item => words.All(word => Contains(item, word))))
        {
            // Along with everything it depends on, since a match that's greyed out couldn't be
            // turned on otherwise. Stops at a setting that's already in, with all of its own.
            for (var item = match; item is not null && ids.Add(item.Id);)
            {
                item = item.DependsOn is null ? null : byId[item.DependsOn];
            }
        }

        return items.Where(item => ids.Contains(item.Id)).ToList();
    }

    private static bool Contains(SettingsFilterItem item, string word) =>
        item.Text.Contains(word, StringComparison.CurrentCultureIgnoreCase)
        || item.Category.Contains(word, StringComparison.CurrentCultureIgnoreCase);
}
