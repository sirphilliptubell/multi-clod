using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MultiClod.App.ClaudeSettings;

/// <summary>Raised when the user commits a changed entry text; <see cref="Index"/> is the stored array position.</summary>
internal sealed record AutoModeEntryEdit(int Index, string OldText, string NewText);

/// <summary>
/// Editor for one <c>autoMode</c> list: its explanation, the "Include built-in defaults" toggle,
/// the entry rows (edit in place, remove) and an add box. It only raises what the user did; the
/// owner writes the file and hands the resulting list back through <see cref="Show"/>.
/// </summary>
internal sealed partial class AutoModeListEditor : UserControl
{
    // Tearing the rows down in Show() moves keyboard focus, which would otherwise be mistaken for
    // the user leaving a row they edited.
    private bool isRefreshing;

    public AutoModeListEditor()
    {
        this.InitializeComponent();
    }

    public AutoModeListKind Kind { get; set; }

    public string Title
    {
        set => this.TitleText.Text = value;
    }

    public string Description
    {
        set => this.DescriptionText.Text = value;
    }

    public event EventHandler<string>? EntryAdded;

    public event EventHandler<AutoModeEntryEdit>? EntryEdited;

    public event EventHandler<string>? EntryRemoved;

    public event EventHandler<bool>? DefaultsToggled;

    public void Show(AutoModeList list)
    {
        this.isRefreshing = true;
        try
        {
            this.EntriesList.ItemsSource = list.Entries.ToList();
            this.EmptyText.Visibility = list.Entries.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            this.DefaultsToggle.IsChecked = list.IncludesDefaults;
            this.ReplaceWarning.Visibility = !list.IncludesDefaults && list.Entries.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            this.AddBox.Clear();
        }
        finally
        {
            this.isRefreshing = false;
        }
    }

    // Checked/Unchecked rather than Click, so toggling through UI Automation (screen readers) writes the file too.
    private void OnDefaultsToggleChanged(object sender, RoutedEventArgs e)
    {
        if (!this.isRefreshing)
        {
            this.DefaultsToggled?.Invoke(this, this.DefaultsToggle.IsChecked == true);
        }
    }

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        this.CommitAdd();
    }

    private void OnAddBoxKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            this.CommitAdd();
        }
    }

    private void CommitAdd()
    {
        var text = this.AddBox.Text.Trim();
        if (text.Length > 0)
        {
            this.EntryAdded?.Invoke(this, text);
        }
    }

    private void OnRemoveClick(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is AutoModeEntry { Text: { } text })
        {
            this.EntryRemoved?.Invoke(this, text);
        }
    }

    private void OnEntryPreviewKeyDown(object sender, KeyEventArgs e)
    {
        var box = (TextBox)sender;
        if (e.Key == Key.Enter)
        {
            e.Handled = true;

            // Moving focus away is what commits (OnEntryLostFocus), so Enter and clicking elsewhere behave the same.
            box.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
        else if (e.Key == Key.Escape && box.DataContext is AutoModeEntry entry)
        {
            e.Handled = true;
            box.Text = entry.Text;
            box.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
    }

    private void OnEntryLostFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (this.isRefreshing || sender is not TextBox { DataContext: AutoModeEntry { Text: { } oldText } entry } box)
        {
            return;
        }

        var newText = box.Text.Trim();
        if (newText != oldText)
        {
            this.EntryEdited?.Invoke(this, new AutoModeEntryEdit(entry.Index, oldText, newText));
        }
    }
}
