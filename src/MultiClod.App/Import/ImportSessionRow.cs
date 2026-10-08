using System.ComponentModel;
using MultiClod.App.Costs;

namespace MultiClod.App.Import;

/// <summary>
/// One row of the Import Session grid: a search hit plus its cost, which is filled in
/// asynchronously after the row is shown (summing a session's transcripts can mean parsing
/// multi-MB files, so it never blocks the search results appearing).
/// </summary>
internal sealed class ImportSessionRow : INotifyPropertyChanged
{
    private string costText = "...";
    private decimal costSortValue = -1m;

    public ImportSessionRow(ClaudeSessionSearchResult result)
    {
        this.Result = result;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ClaudeSessionSearchResult Result { get; }

    public string ProjectDirectoryName => this.Result.ProjectDirectoryName;

    public string MatchedFileDisplayPath => this.Result.MatchedFileDisplayPath;

    public string SummaryOrSessionId => this.Result.SummaryOrSessionId;

    public Guid ParentSessionId => this.Result.ParentSessionId;

    public DateTime LastModified => this.Result.LastModified;

    public string CostText
    {
        get => this.costText;
        private set
        {
            this.costText = value;
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.CostText)));
        }
    }

    // Still-loading rows sort lowest; priced rows by amount.
    public decimal CostSortValue
    {
        get => this.costSortValue;
        private set
        {
            this.costSortValue = value;
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.CostSortValue)));
        }
    }

    /// <summary>Computes the session's cost (main log + subagents) on the calling thread - call off the UI thread.</summary>
    public static SessionCostSummary ComputeSummary(string mainFilePath)
    {
        var files = new List<string> { mainFilePath };
        files.AddRange(ClaudeSessionLayoutFor(mainFilePath));
        return SessionCostAggregator.Aggregate(files.Select(f => SessionCostFileProcessor.ProcessFile(f).ModelCostsUsd));
    }

    // Must run on the UI thread (raises PropertyChanged).
    public void ApplySummary(SessionCostSummary summary)
    {
        this.CostText = SessionCostAggregator.FormatBadge(summary) ?? CostFormatting.FormatKnownAmount(0m);
        this.CostSortValue = summary.KnownTotalUsd;
    }

    public void ApplyFailure() => this.CostText = "?";

    private static IEnumerable<string> ClaudeSessionLayoutFor(string mainFilePath) =>
        Validation.ClaudeSessionLayout.FromMainLogPath(mainFilePath).EnumerateSubagentFiles();
}
