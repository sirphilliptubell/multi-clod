using System.Windows;
using System.Windows.Controls;
using MultiClod.App.ClaudeSettings;

namespace MultiClod.App.Settings;

/// <summary>
/// A Claude setting with a drop-down. Only shows what it's told to and reports what the user
/// picks - it never saves anything itself.
/// </summary>
public class ClaudeChoiceRow : SettingItem
{
    private readonly ComboBox combo = new();
    private readonly StackPanel panel = new();

    private bool suppressChangeEvents;

    public ClaudeChoiceRow()
    {
        this.combo.SelectionChanged += this.OnSelectionChanged;
        this.panel.Children.Add(this.combo);
        this.Content = this.panel;
    }

    /// <summary>Raised when the user (not <see cref="Show"/>) picks something.</summary>
    internal event Action<ClaudeChoice>? ChoicePicked;

    /// <summary>Something that belongs right below the drop-down, such as a field for a custom value.</summary>
    public UIElement? Extra
    {
        get => this.panel.Children.Count > 1 ? this.panel.Children[1] : null;
        set
        {
            this.panel.Children.RemoveRange(1, this.panel.Children.Count - 1);
            if (value is not null)
            {
                this.panel.Children.Add(value);
            }
        }
    }

    protected override Control TitledControl => this.combo;

    /// <summary>
    /// Fills the drop-down. A selected choice that isn't among the others is added to them; null
    /// selects nothing.
    /// </summary>
    internal void Show(IEnumerable<ClaudeChoice> choices, ClaudeChoice? selected)
    {
        this.suppressChangeEvents = true;
        var items = this.combo.Items;
        items.Clear();
        ComboBoxItem? selectedItem = null;
        foreach (var choice in selected is null ? choices : choices.Append(selected).Distinct())
        {
            var item = new ComboBoxItem { Tag = choice, Content = choice.Label };
            items.Add(item);
            if (choice == selected)
            {
                selectedItem = item;
            }
        }

        this.combo.SelectedItem = selectedItem;
        this.suppressChangeEvents = false;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!this.suppressChangeEvents && this.combo.SelectedItem is ComboBoxItem { Tag: ClaudeChoice choice })
        {
            this.ChoicePicked?.Invoke(choice);
        }
    }
}
