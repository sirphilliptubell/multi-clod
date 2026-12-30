using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;

namespace MultiClod.App.Settings;

/// <summary>
/// The layout both settings pages share: a header, a search box, and the page's categories beside
/// the settings of the selected one. Its items are <see cref="SettingsCategory"/>s. All settings
/// stay in place and only their visibility changes, so the pages can use their controls without
/// caring what's shown.
/// </summary>
[TemplatePart(Name = SearchBoxPart, Type = typeof(TextBox))]
[TemplatePart(Name = ClearButtonPart, Type = typeof(Button))]
[TemplatePart(Name = CategoryListPart, Type = typeof(ListBox))]
[TemplatePart(Name = ScrollerPart, Type = typeof(ScrollViewer))]
public class SettingsPageLayout : HeaderedItemsControl
{
    public static readonly DependencyProperty AreSettingsEnabledProperty =
        DependencyProperty.Register(nameof(AreSettingsEnabled), typeof(bool), typeof(SettingsPageLayout), new PropertyMetadata(true));

    private const string SearchBoxPart = "PART_SearchBox";
    private const string ClearButtonPart = "PART_ClearButton";
    private const string CategoryListPart = "PART_CategoryList";
    private const string ScrollerPart = "PART_Scroller";

    private static readonly DependencyPropertyKey HasNoMatchesPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasNoMatches), typeof(bool), typeof(SettingsPageLayout), new PropertyMetadata(false));

    public static readonly DependencyProperty HasNoMatchesProperty = HasNoMatchesPropertyKey.DependencyProperty;

    private TextBox? searchBox;
    private ListBox? categoryList;
    private ScrollViewer? scroller;

    // Shown while there's no search, including once one is cleared.
    private string? category;

    // What the current search is narrowed to, if anything.
    private string? searchCategory;

    // Set while this changes the search box or the list itself.
    private bool suppressChangeEvents;

    static SettingsPageLayout()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SettingsPageLayout), new FrameworkPropertyMetadata(typeof(SettingsPageLayout)));
    }

    /// <summary>Raised before settings that are currently shown get hidden, whether by a search or another category.</summary>
    internal event Action? HidingSettings;

    /// <summary>Whether the settings can be changed. Searching and selecting categories always works.</summary>
    public bool AreSettingsEnabled
    {
        get => (bool)this.GetValue(AreSettingsEnabledProperty);
        set => this.SetValue(AreSettingsEnabledProperty, value);
    }

    public bool HasNoMatches => (bool)this.GetValue(HasNoMatchesProperty);

    private string Search => this.searchBox?.Text ?? string.Empty;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        this.searchBox = (TextBox)this.GetTemplateChild(SearchBoxPart);
        this.categoryList = (ListBox)this.GetTemplateChild(CategoryListPart);
        this.scroller = (ScrollViewer)this.GetTemplateChild(ScrollerPart);
        this.searchBox.TextChanged += this.OnSearchTextChanged;
        this.searchBox.PreviewKeyDown += this.OnSearchBoxPreviewKeyDown;
        this.categoryList.SelectionChanged += this.OnCategorySelectionChanged;
        ((Button)this.GetTemplateChild(ClearButtonPart)).Click += (_, _) =>
        {
            this.ClearSearch();
            this.searchBox.Focus();
        };
        this.ApplyFilter();
    }

    internal void ClearSearch()
    {
        if (this.Search.Length > 0)
        {
            this.searchBox!.Clear();
        }
    }

    internal void FocusSearch()
    {
        this.searchBox?.Focus();
        this.searchBox?.SelectAll();
    }

    // The one for an ItemsControl only reports its items, which would keep the rest of the
    // template from screen readers.
    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    protected override bool IsItemItsOwnContainerOverride(object item) => item is SettingsCategory;

    protected override DependencyObject GetContainerForItemOverride() => new SettingsCategory();

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!SettingsFilter.IsSearch(this.Search))
        {
            this.searchCategory = null;
        }

        this.ApplyFilter();
    }

    private void OnSearchBoxPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && this.Search.Length > 0)
        {
            e.Handled = true;
            this.ClearSearch();
        }
        else if (e.Key == Key.Down && this.categoryList!.Items.Count > 0)
        {
            // The window turns off Tab navigation for the sake of the embedded terminals, so
            // this is the way into the list without a mouse.
            e.Handled = true;
            var index = Math.Max(this.categoryList.SelectedIndex, 0);
            this.categoryList.SelectedIndex = index;
            (this.categoryList.ItemContainerGenerator.ContainerFromIndex(index) as ListBoxItem)?.Focus();
        }
    }

    private void OnCategorySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        // Null when the user deselects it with Ctrl+click, which widens a search again.
        var selected = this.categoryList!.SelectedItem as string;
        this.category = selected ?? this.category;
        this.searchCategory = SettingsFilter.IsSearch(this.Search) ? selected : null;
        this.ApplyFilter();
    }

    private void ApplyFilter()
    {
        var categories = this.Items.OfType<SettingsCategory>().ToList();
        var settings = categories
            .SelectMany(category => category.Items.OfType<SettingItem>().Select(setting => (Category: category, Setting: setting)))
            .Select((entry, index) => (entry.Category, entry.Setting, Id: entry.Setting.Name is { Length: > 0 } name ? name : $"#{index}"))
            .ToList();
        var isSearch = SettingsFilter.IsSearch(this.Search);
        var result = SettingsFilter.Apply(
            settings.Select(s => new SettingsFilterItem(s.Id, s.Category.Title, s.Setting.GetSearchText(), s.Setting.DependsOn)).ToList(),
            this.Search,
            isSearch ? this.searchCategory : this.category);
        if (isSearch)
        {
            this.searchCategory = result.SelectedCategory;
        }
        else
        {
            this.category = result.SelectedCategory;
        }

        if (settings.Any(s => s.Setting.Visibility == Visibility.Visible && s.Category.Visibility == Visibility.Visible && !result.VisibleIds.Contains(s.Id)))
        {
            this.HidingSettings?.Invoke();
        }

        foreach (var (_, setting, id) in settings)
        {
            setting.Visibility = result.VisibleIds.Contains(id) ? Visibility.Visible : Visibility.Collapsed;
        }

        foreach (var category in categories)
        {
            category.Visibility = category.Items.OfType<SettingItem>().Any(setting => setting.Visibility == Visibility.Visible)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        this.SetValue(HasNoMatchesPropertyKey, result.VisibleIds.Count == 0);
        this.scroller!.ScrollToTop();

        // Only replaced when different, so that the entry the user is on keeps the focus.
        this.suppressChangeEvents = true;
        if (!result.Categories.SequenceEqual(this.categoryList!.Items.OfType<string>()))
        {
            this.categoryList.ItemsSource = result.Categories;
        }

        this.categoryList.SelectedItem = result.SelectedCategory;
        this.suppressChangeEvents = false;
    }
}
