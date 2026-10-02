using System;
using System.Threading;
using System.Windows;
using MultiClod.App.Native;
using MultiClod.Git.Operations;

namespace MultiClod.App;

/// <summary>
/// Modeless window OnDelete opens - lazily, only once a worktree turns out to actually have
/// submodules to walk - while WorktreeRemovalModel.CheckAsync runs, so a slow or hung submodule
/// status check can't freeze MainWindow the way it used to (the check is asynchronous, and Cancel
/// kills whichever git process is currently running). Report is not a public
/// IProgress&lt;WorktreeCheckProgress&gt; implementation, unlike DeeplinkProgressWindow's own
/// IProgress sink - MainWindow always calls it directly, from a System.Progress&lt;T&gt; it built
/// on the UI thread.
/// </summary>
public partial class WorktreeCheckProgressWindow : Window
{
    private readonly CancellationTokenSource cancellationTokenSource;

    public WorktreeCheckProgressWindow(CancellationTokenSource cancellationTokenSource)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);
        this.cancellationTokenSource = cancellationTokenSource;
    }

    // MainWindow only ever calls this via a System.Progress<T> it constructed on the UI thread, so
    // (unlike DeeplinkProgressWindow's own IProgress sink, called directly from a background
    // thread) no Dispatcher.Invoke is needed here - Progress<T> already marshalled it.
    internal void Report(WorktreeCheckProgress progress)
    {
        this.StatusText.Text = $"Checking submodule '{progress.RelativePath}' ({progress.Index}/{progress.Total})...";
        this.ProgressBarControl.IsIndeterminate = false;
        this.ProgressBarControl.Maximum = progress.Total;
        this.ProgressBarControl.Value = progress.Index;
    }

    private void OnCancelClicked(object sender, RoutedEventArgs e) => this.cancellationTokenSource.Cancel();
}
