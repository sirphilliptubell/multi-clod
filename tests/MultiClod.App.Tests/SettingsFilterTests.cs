using MultiClod.App.Settings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SettingsFilterTests
{
    private static readonly SettingsFilterItem[] Items =
    [
        new("theme", "Appearance", "Theme\nDark\nLight"),
        new("folder", "Sessions", "Default root folder\nNew sessions default to this folder."),
        new("mode", "Sessions", "Default permission mode\nPlan mode"),
        new("create", "Worktrees", "Start new sessions with a git worktree"),
        new("delete", "Worktrees", "Delete worktrees when sessions are deleted"),
        new("clean", "Worktrees", "Require clean worktrees before deletion", "delete"),
        new("auto", "Worktrees", "Skip the confirmation", "clean"),
        new("backup", "Backups", "Back up user CLAUDE.md"),
    ];

    [Test]
    [Arguments("", null, "Appearance", "theme")]
    [Arguments("   ", null, "Appearance", "theme")]
    [Arguments("", "Sessions", "Sessions", "folder,mode")]
    [Arguments("", "Gone", "Appearance", "theme")]
    public async Task NoSearch_ShowsOneCategoryAndListsAll(string search, string? selected, string expectedCategory, string expectedIds)
    {
        var result = SettingsFilter.Apply(Items, search, selected);

        await Assert.That(string.Join(",", result.Categories)).IsEqualTo("Appearance,Sessions,Worktrees,Backups");
        await Assert.That(result.SelectedCategory).IsEqualTo(expectedCategory);
        await Assert.That(Ids(result)).IsEqualTo(expectedIds);
    }

    [Test]
    [Arguments("dark", "Appearance", "theme")]
    [Arguments("SESSIONS", "Sessions,Worktrees", "folder,mode,create,delete")]
    [Arguments("  mode   default ", "Sessions", "mode")]
    [Arguments("delete worktree", "Worktrees", "delete")]
    [Arguments("backups", "Backups", "backup")]
    [Arguments("worktrees skip", "Worktrees", "delete,clean,auto")]
    [Arguments("require", "Worktrees", "delete,clean")]
    [Arguments("nothing", "", "")]
    [Arguments("dark backup", "", "")]
    public async Task Search_ShowsMatchesAndWhatTheyDependOn(string search, string expectedCategories, string expectedIds)
    {
        var result = SettingsFilter.Apply(Items, search, null);

        await Assert.That(string.Join(",", result.Categories)).IsEqualTo(expectedCategories);
        await Assert.That(result.SelectedCategory).IsNull();
        await Assert.That(Ids(result)).IsEqualTo(expectedIds);
    }

    [Test]
    public async Task Search_NarrowedToACategory_StillListsTheOthers()
    {
        var result = SettingsFilter.Apply(Items, "sessions", "Worktrees");

        await Assert.That(string.Join(",", result.Categories)).IsEqualTo("Sessions,Worktrees");
        await Assert.That(result.SelectedCategory).IsEqualTo("Worktrees");
        await Assert.That(Ids(result)).IsEqualTo("create,delete");
    }

    [Test]
    public async Task Search_SelectedCategoryWithoutMatches_ShowsAllResults()
    {
        var result = SettingsFilter.Apply(Items, "folder", "Worktrees");

        await Assert.That(result.SelectedCategory).IsNull();
        await Assert.That(Ids(result)).IsEqualTo("folder");
    }

    private static string Ids(SettingsFilterResult result) =>
        string.Join(",", Items.Select(item => item.Id).Where(result.VisibleIds.Contains));
}
