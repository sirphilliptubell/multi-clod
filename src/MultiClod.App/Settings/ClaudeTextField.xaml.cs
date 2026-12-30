using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MultiClod.App.Settings;

/// <summary>
/// A text box whose content counts only once the user presses Enter or leaves it. Until then it
/// has a pending edit, which its owner must not overwrite.
/// </summary>
public partial class ClaudeTextField : UserControl
{
    private bool suppressChangeEvents;

    // What the box was filled in with, to tell an actual edit from just passing through.
    private string initialText = string.Empty;

    public ClaudeTextField()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// Raised with the trimmed text once the user is done. The edit is no longer pending by then,
    /// so the handler is free to call <see cref="Show"/>.
    /// </summary>
    internal event Action<string>? Committed;

    /// <summary>Raised when the user left without changing anything.</summary>
    internal event Action? Abandoned;

    public string Label
    {
        get => AutomationProperties.GetName(this.Box);
        set => AutomationProperties.SetName(this.Box, value);
    }

    /// <summary>What to tell the user if they enter nothing; null if that's allowed.</summary>
    public string? BlankMessage { get; set; }

    internal bool HasPendingEdit { get; private set; }

    internal void Show(string text, string? message = null)
    {
        this.suppressChangeEvents = true;
        this.initialText = text;
        this.Box.Text = text;
        this.HasPendingEdit = false;
        this.ShowMessage(message);
        this.suppressChangeEvents = false;
    }

    /// <summary>Starts an edit without waiting for the user to type.</summary>
    internal void BeginEdit()
    {
        this.HasPendingEdit = true;

        // Deferred until this has been laid out and the drop-down that led here has finished
        // closing, which moves focus back to it.
        this.Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
        {
            this.Box.Focus();
            this.Box.SelectAll();
        });
    }

    internal void DiscardPendingEdit() => this.HasPendingEdit = false;

    internal void Commit(bool isExplicit = false)
    {
        if (!this.HasPendingEdit)
        {
            return;
        }

        if (!isExplicit && this.Box.Text == this.initialText)
        {
            this.HasPendingEdit = false;
            this.Abandoned?.Invoke();
            return;
        }

        var text = this.Box.Text.Trim();
        if (text.Length == 0 && this.BlankMessage is not null)
        {
            this.ShowMessage(this.BlankMessage);
            return;
        }

        this.HasPendingEdit = false;
        this.Committed?.Invoke(text);
    }

    private void ShowMessage(string? message)
    {
        this.MessageText.Text = message ?? string.Empty;
        this.MessageText.Visibility = message is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!this.suppressChangeEvents)
        {
            this.HasPendingEdit = true;
        }
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            this.HasPendingEdit = true;
            this.Commit(isExplicit: true);
        }
    }

    // Deferred so that what the user clicked instead wins if it replaced this edit. Switching to
    // another app doesn't come here: that only takes the keyboard focus away.
    private void OnLostFocus(object sender, RoutedEventArgs e) =>
        this.Dispatcher.BeginInvoke(DispatcherPriority.Input, () => this.Commit());
}
