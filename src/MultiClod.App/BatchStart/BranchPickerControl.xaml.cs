using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace MultiClod.App.BatchStart;

/// <summary>
/// Reusable From/To Branch grid cell: shows "N/A" when the row's resolved directory isn't (or
/// won't become) a git repo, otherwise a searchable combo over that repo's branches - mirrors
/// AddSessionDialog's BranchCombo (filter-as-you-type via ICollectionView, since
/// IsTextSearchEnabled only jumps to a match rather than narrowing the list), but as a
/// standalone control so both branch columns in the Batch Start grid can share one implementation.
/// A typed value that isn't in the list is still accepted - BatchStartPlanningModel decides
/// afterward whether that's an error, same as AddSessionDialog's own OnAddClick validation.
/// </summary>
public partial class BranchPickerControl : UserControl
{
    public static readonly DependencyProperty BranchesProperty = DependencyProperty.Register(
        nameof(Branches), typeof(IEnumerable<string>), typeof(BranchPickerControl),
        new PropertyMetadata(Array.Empty<string>(), OnBranchesChanged));

    public static readonly DependencyProperty IsRepoProperty = DependencyProperty.Register(
        nameof(IsRepo), typeof(bool), typeof(BranchPickerControl),
        new PropertyMetadata(false, OnIsRepoChanged));

    public static readonly DependencyProperty SelectedBranchProperty = DependencyProperty.Register(
        nameof(SelectedBranch), typeof(string), typeof(BranchPickerControl),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedBranchChanged));

    private readonly List<string> allBranches = [];
    private string filterText = string.Empty;
    private bool suppressTextChanged;

    public BranchPickerControl()
    {
        this.InitializeComponent();
    }

    public IEnumerable<string> Branches
    {
        get => (IEnumerable<string>)this.GetValue(BranchesProperty);
        set => this.SetValue(BranchesProperty, value);
    }

    public bool IsRepo
    {
        get => (bool)this.GetValue(IsRepoProperty);
        set => this.SetValue(IsRepoProperty, value);
    }

    public string SelectedBranch
    {
        get => (string)this.GetValue(SelectedBranchProperty);
        set => this.SetValue(SelectedBranchProperty, value);
    }

    private static void OnBranchesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((BranchPickerControl)d).RefreshBranchList();
    }

    private static void OnIsRepoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (BranchPickerControl)d;
        var isRepo = (bool)e.NewValue;
        control.NotApplicableText.Visibility = isRepo ? Visibility.Collapsed : Visibility.Visible;
        control.BranchCombo.Visibility = isRepo ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void OnSelectedBranchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (BranchPickerControl)d;
        if (control.suppressTextChanged)
        {
            return;
        }

        control.suppressTextChanged = true;
        control.BranchCombo.Text = (string)e.NewValue;
        control.suppressTextChanged = false;
    }

    private void RefreshBranchList()
    {
        this.allBranches.Clear();
        this.allBranches.AddRange(this.Branches);

        this.filterText = string.Empty;
        var view = CollectionViewSource.GetDefaultView(this.allBranches);
        view.Filter = this.FilterBranch;
        this.BranchCombo.ItemsSource = view;
    }

    private bool FilterBranch(object item) =>
        this.filterText.Length == 0 || (item is string branch && branch.Contains(this.filterText, StringComparison.OrdinalIgnoreCase));

    private void OnBranchComboTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressTextChanged)
        {
            return;
        }

        this.filterText = this.BranchCombo.Text;
        (this.BranchCombo.ItemsSource as ICollectionView)?.Refresh();

        this.suppressTextChanged = true;
        this.SelectedBranch = this.BranchCombo.Text;
        this.suppressTextChanged = false;
    }
}
