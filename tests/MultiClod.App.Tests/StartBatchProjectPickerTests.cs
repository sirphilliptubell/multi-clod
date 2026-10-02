using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class StartBatchProjectPickerTests
{
    private static readonly string[] Projects = ["Payroll", "Benefits"];

    [Test]
    public async Task BuildEntries_AddsUncategorizedWhenMissing()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        await Assert.That(entries).IsEquivalentTo(new[] { "Uncategorized", "Payroll", "Benefits" });
    }

    [Test]
    public async Task BuildEntries_DoesNotDuplicateExistingUncategorized()
    {
        var entries = StartBatchProjectPicker.BuildEntries(["Uncategorized", "Payroll"]);

        await Assert.That(entries).IsEquivalentTo(new[] { "Uncategorized", "Payroll" });
    }

    [Test]
    public async Task Initial_RequestedProjectMatchesCaseInsensitively_PreselectsExistingName()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        var state = StartBatchProjectPicker.Initial(entries, "payroll", selectedProjectName: "Benefits");

        await Assert.That(state).IsEqualTo(new ProjectPickerState("Payroll", false, string.Empty));
    }

    [Test]
    public async Task Initial_RequestedProjectUnknown_StartsOnNewProjectWithNamePrefilled()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        var state = StartBatchProjectPicker.Initial(entries, "Foo", selectedProjectName: "Benefits");

        await Assert.That(state).IsEqualTo(new ProjectPickerState(null, true, "Foo"));
    }

    [Test]
    public async Task Initial_NoRequestedProject_PreselectsSelectedProject()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        var state = StartBatchProjectPicker.Initial(entries, requestedProject: null, selectedProjectName: "Benefits");

        await Assert.That(state).IsEqualTo(new ProjectPickerState("Benefits", false, string.Empty));
    }

    [Test]
    public async Task Initial_NoRequestedProjectAndNoSelection_FallsBackToUncategorized()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        var state = StartBatchProjectPicker.Initial(entries, requestedProject: null, selectedProjectName: null);

        await Assert.That(state).IsEqualTo(new ProjectPickerState("Uncategorized", false, string.Empty));
    }

    [Test]
    public async Task Initial_RequestedUncategorized_MatchesTheImplicitEntry()
    {
        var entries = StartBatchProjectPicker.BuildEntries(Projects);

        var state = StartBatchProjectPicker.Initial(entries, "uncategorized", selectedProjectName: null);

        await Assert.That(state).IsEqualTo(new ProjectPickerState("Uncategorized", false, string.Empty));
    }
}
