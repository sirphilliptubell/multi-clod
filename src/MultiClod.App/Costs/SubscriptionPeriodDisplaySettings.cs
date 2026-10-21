using System.ComponentModel;
using System.Windows;

namespace MultiClod.App.Costs;

/// <summary>
/// Live-bindable state for the subscription-period text in the main window's title bar: the user's setting
/// (Configure), the cost data (Attach), and CostDisplaySettings.ShowCosts together decide whether
/// the text is shown and what it says. Same singleton-with-INotifyPropertyChanged shape as
/// CostDisplaySettings. MainWindow.xaml.cs is the only writer.
/// </summary>
public sealed class SubscriptionPeriodDisplaySettings : INotifyPropertyChanged
{
    public static readonly SubscriptionPeriodDisplaySettings Instance = new();

    private SubscriptionPeriodCostTracker? tracker;
    private bool enabled;
    private int startDay = 1;
    private string stripText = string.Empty;
    private int refreshQueued;

    private SubscriptionPeriodDisplaySettings()
    {
        CostDisplaySettings.Instance.PropertyChanged += (_, _) => this.Refresh();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string StripText
    {
        get => this.stripText;
        private set
        {
            if (this.stripText == value)
            {
                return;
            }

            this.stripText = value;
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.StripText)));
        }
    }

    // The text MainWindow appends to its title bar; empty while the strip is off or costs are hidden.
    public string TitleText =>
        this.enabled && this.tracker is not null && CostDisplaySettings.Instance.ShowCosts ? this.stripText : string.Empty;

    internal void Attach(SubscriptionPeriodCostTracker periodTracker)
    {
        this.tracker = periodTracker;
        periodTracker.Changed += this.QueueRefresh;
        this.Refresh();
    }

    public void Configure(bool isEnabled, int day)
    {
        this.enabled = isEnabled;
        this.startDay = day;
        this.Refresh();
    }

    // The tracker raises Changed from background threads, once per processed file - coalesce into
    // at most one pending UI-thread refresh instead of queueing one per event.
    private void QueueRefresh()
    {
        if (!this.enabled || Interlocked.Exchange(ref this.refreshQueued, 1) == 1)
        {
            return;
        }

        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null)
        {
            Interlocked.Exchange(ref this.refreshQueued, 0);
            return;
        }

        dispatcher.BeginInvoke(() =>
        {
            Interlocked.Exchange(ref this.refreshQueued, 0);
            this.Refresh();
        });
    }

    private void Refresh()
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.TitleText)));

        if (this.enabled && this.tracker is { } periodTracker)
        {
            this.StripText = SubscriptionPeriodStrip.Build(periodTracker, this.startDay, DateTime.Now);
        }
    }
}
