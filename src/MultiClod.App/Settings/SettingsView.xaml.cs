using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using MultiClod.App.Costs;
using MultiClod.App.Persistence;
using MultiClod.App.Theming;

namespace MultiClod.App.Settings;

/// <summary>
/// Canvas content for the Settings rail section: a left-nav list of categories (SectionList),
/// each selecting which single StackPanel of toggles/fields is visible on the right. Every control
/// still applies immediately (no separate Save step, unlike MarkdownEditorView) - each one is just
/// a persisted value, not an edit a user could accidentally lose. New settings are added to the
/// existing category StackPanel they belong to in SettingsView.xaml, same pattern as the ones there.
/// </summary>
public partial class SettingsView : UserControl
{
    // Set while LoadSettings itself is applying the persisted value, so that doesn't re-fire
    // the *Changed events below as if the user had just changed something.
    private bool suppressChangeEvents;

    // What AggregateRepositoryMinimumSubmoduleCountBox reverts to on invalid/empty input - see
    // OnAggregateRepositoryMinimumSubmoduleCountLostFocus. Kept separate from the box's own Text
    // (which the user is actively editing) rather than re-reading AppSettings, since SettingsView
    // has no other reference to the live AppSettings instance MainWindow owns.
    private int lastPersistedAggregateRepositoryMinimumSubmoduleCount;

    public SettingsView()
    {
        this.InitializeComponent();

        // Not set from LoadSettings (which only runs once, at startup, and shouldn't re-navigate
        // the panel if it's ever reloaded) - just an initial selection for the nav list itself.
        this.SectionList.SelectedIndex = 0;
    }

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle, with the new value -
    /// MainWindow persists it and pushes it to every currently-running session's pane.
    /// </summary>
    internal event EventHandler<bool>? UseShiftEnterForNewlineChanged;

    /// <summary>
    /// Raised only in response to the user picking a folder via Browse... - MainWindow persists it.
    /// </summary>
    internal event EventHandler<string?>? DefaultRootFolderChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// </summary>
    internal event EventHandler<bool>? UseWorktreeByDefaultChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it
    /// and pushes it live into Git\WorktreeGlyphDisplaySettings.Instance.
    /// </summary>
    internal event EventHandler<bool>? ShowWorktreeGlyphChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by AddSessionDialog as the default state of its own "Check out submodules" checkbox.
    /// </summary>
    internal event EventHandler<bool>? CheckoutSubmodulesByDefaultChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by AddSessionDialog as the default state of its own "...recursively" checkbox.
    /// </summary>
    internal event EventHandler<bool>? CheckoutSubmodulesRecursivelyByDefaultChanged;

    /// <summary>
    /// Raised only in response to the user actually picking a radio option - MainWindow persists
    /// it and applies it to sessions launched from then on.
    /// </summary>
    internal event EventHandler<ClaudePermissionMode>? DefaultPermissionModeChanged;

    /// <summary>
    /// Raised only in response to the user picking a different theme radio button - MainWindow
    /// persists it and applies it (see ThemeManager).
    /// </summary>
    internal event EventHandler<AppTheme>? ThemeChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it
    /// and pushes it live into Costs\CostDisplaySettings.Instance.
    /// </summary>
    internal event EventHandler<bool>? ShowCostsChanged;

    /// <summary>
    /// Raised only in response to the user picking a different minimum tier - MainWindow persists
    /// it and pushes it live into Costs\ModelTierGlyphDisplaySettings.Instance.
    /// </summary>
    internal event EventHandler<ModelTier>? ModelTierGlyphMinimumTierChanged;

    /// <summary>
    /// Raised only in response to the user clicking a swatch in HaikuColorPicker - MainWindow
    /// persists it and pushes it live into Costs\ModelTierGlyphDisplaySettings.Instance.
    /// </summary>
    internal event EventHandler<string>? ModelTierGlyphHaikuColorChanged;

    /// <summary>
    /// Raised only in response to the user clicking a swatch in SonnetColorPicker - see
    /// <see cref="ModelTierGlyphHaikuColorChanged"/>.
    /// </summary>
    internal event EventHandler<string>? ModelTierGlyphSonnetColorChanged;

    /// <summary>
    /// Raised only in response to the user clicking a swatch in OpusColorPicker - see
    /// <see cref="ModelTierGlyphHaikuColorChanged"/>.
    /// </summary>
    internal event EventHandler<string>? ModelTierGlyphOpusColorChanged;

    /// <summary>
    /// Raised only in response to the user clicking a swatch in FableColorPicker - see
    /// <see cref="ModelTierGlyphHaikuColorChanged"/>.
    /// </summary>
    internal event EventHandler<string>? ModelTierGlyphFableColorChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Only applies to sessions launched after this is changed (it's an env var passed at launch),
    /// same caveat as DefaultPermissionModeChanged.
    /// </summary>
    internal event EventHandler<bool>? DisableMouseCopyChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle, with the new value -
    /// MainWindow persists it and pushes it to every currently-running session's pane, same as
    /// UseShiftEnterForNewlineChanged (it's a per-pane remap, not an env var passed at launch, so
    /// it can take effect immediately rather than only on the next new session).
    /// </summary>
    internal event EventHandler<bool>? RemapCtrlZForUndoChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by MainWindow.OnDelete as the default state of WorktreeDeletionDialog's own "Delete
    /// worktree from disk" checkbox.
    /// </summary>
    internal event EventHandler<bool>? DeleteWorktreesOnSessionDeleteChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by MainWindow.OnDelete as the default state of WorktreeDeletionDialog's own "Require
    /// clean before deleting" checkbox, and as part of the auto-delete-clean fast path's gate.
    /// </summary>
    internal event EventHandler<bool>? RequireCleanWorktreesBeforeDeletionChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by MainWindow.OnDelete's auto-delete-clean fast path.
    /// </summary>
    internal event EventHandler<bool>? AutoDeleteCleanWorktreesChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by WorktreeRemovalModel.IsAggregateRepository as part of the delete-worktree gate.
    /// </summary>
    internal event EventHandler<bool>? EnableAggregateRepositoryWorktreeHandlingChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by MainWindow.OnDelete as the default state of WorktreeDeletionProgressWindow's own
    /// "Close automatically when finished" checkbox.
    /// </summary>
    internal event EventHandler<bool>? AutoCloseWorktreeDeletionProgressWindowChanged;

    /// <summary>
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it.
    /// Read by MainWindow.OnAddSession, which only passes WorktreeRootFolder down to
    /// AddSessionDialog while this is on.
    /// </summary>
    internal event EventHandler<bool>? UseWorktreeRootFolderChanged;

    /// <summary>
    /// Raised only in response to the user picking a folder via Browse... - MainWindow persists it.
    /// </summary>
    internal event EventHandler<string?>? WorktreeRootFolderChanged;

    /// <summary>
    /// Raised only once the user leaves the field with a valid non-negative integer - MainWindow
    /// persists it. Invalid input reverts the box to the last persisted value instead of raising
    /// this (see OnAggregateRepositoryMinimumSubmoduleCountLostFocus).
    /// </summary>
    internal event EventHandler<int>? AggregateRepositoryMinimumSubmoduleCountChanged;

    /// <summary>
    /// Raised on every edit to the pattern list (one pattern per line) - MainWindow persists it.
    /// </summary>
    internal event EventHandler<IReadOnlyList<string>>? AggregateRepositoryPatternsChanged;

    internal void LoadSettings(AppSettings settings)
    {
        this.suppressChangeEvents = true;
        this.ShiftEnterToggle.IsChecked = settings.UseShiftEnterForNewline;
        this.DefaultRootFolderBox.Text = settings.DefaultRootFolder ?? string.Empty;
        this.ShowWorktreeGlyphToggle.IsChecked = settings.ShowWorktreeGlyph;
        this.WorktreeToggle.IsChecked = settings.UseWorktreeByDefault;
        this.CheckoutSubmodulesByDefaultToggle.IsChecked = settings.CheckoutSubmodulesByDefault;
        this.CheckoutSubmodulesRecursivelyByDefaultToggle.IsChecked = settings.CheckoutSubmodulesRecursivelyByDefault;
        this.ShowCostsToggle.IsChecked = settings.ShowCosts;
        this.ModelTierMinimumCombo.SelectedIndex = settings.ModelTierGlyphMinimumTier switch
        {
            ModelTier.Sonnet => 1,
            ModelTier.Opus => 2,
            ModelTier.Fable => 3,
            _ => 0,
        };
        this.HaikuColorPicker.SelectedHex = settings.ModelTierGlyphHaikuColorHex;
        this.SonnetColorPicker.SelectedHex = settings.ModelTierGlyphSonnetColorHex;
        this.OpusColorPicker.SelectedHex = settings.ModelTierGlyphOpusColorHex;
        this.FableColorPicker.SelectedHex = settings.ModelTierGlyphFableColorHex;
        this.DisableMouseCopyToggle.IsChecked = settings.DisableMouseCopy;
        this.RemapCtrlZForUndoToggle.IsChecked = settings.RemapCtrlZForUndo;
        this.DeleteWorktreesOnSessionDeleteToggle.IsChecked = settings.DeleteWorktreesOnSessionDelete;
        this.RequireCleanWorktreesBeforeDeletionToggle.IsChecked = settings.RequireCleanWorktreesBeforeDeletion;
        this.AutoDeleteCleanWorktreesToggle.IsChecked = settings.AutoDeleteCleanWorktrees;
        this.AutoCloseWorktreeDeletionProgressWindowToggle.IsChecked = settings.AutoCloseWorktreeDeletionProgressWindow;
        this.UseWorktreeRootFolderToggle.IsChecked = settings.UseWorktreeRootFolder;
        this.WorktreeRootFolderBox.Text = settings.WorktreeRootFolder ?? string.Empty;
        this.EnableAggregateRepositoryWorktreeHandlingToggle.IsChecked = settings.EnableAggregateRepositoryWorktreeHandling;
        this.lastPersistedAggregateRepositoryMinimumSubmoduleCount = settings.AggregateRepositoryMinimumSubmoduleCount;
        this.AggregateRepositoryMinimumSubmoduleCountBox.Text = settings.AggregateRepositoryMinimumSubmoduleCount.ToString();
        this.AggregateRepositoryPatternsBox.Text = string.Join(Environment.NewLine, settings.AggregateRepositoryPatterns);

        this.PermissionModeCombo.SelectedIndex = settings.DefaultPermissionMode switch
        {
            ClaudePermissionMode.Auto => 1,
            ClaudePermissionMode.AcceptEdits => 2,
            ClaudePermissionMode.Plan => 3,
            ClaudePermissionMode.BypassPermissions => 4,
            _ => 0,
        };

        this.GetThemeRadio(settings.Theme).IsChecked = true;
        this.UpdateWorktreeSettingsCascade();
        this.suppressChangeEvents = false;
    }

    /// <summary>
    /// Keeps RequireCleanWorktreesRow/AutoDeleteCleanWorktreesRow greyed out (not collapsed - see
    /// their own XAML remarks) whenever the toggle they're nested under is off, cascading down
    /// through all three: DeleteWorktreesOnSessionDeleteToggle gates
    /// RequireCleanWorktreesBeforeDeletionToggle, which in turn gates AutoDeleteCleanWorktreesToggle.
    /// </summary>
    private void UpdateWorktreeSettingsCascade()
    {
        var requireCleanEnabled = this.DeleteWorktreesOnSessionDeleteToggle.IsChecked == true;
        var autoDeleteEnabled = requireCleanEnabled && this.RequireCleanWorktreesBeforeDeletionToggle.IsChecked == true;

        SetRowEnabled(this.RequireCleanWorktreesRow, this.RequireCleanWorktreesDescription, requireCleanEnabled);
        SetRowEnabled(this.AutoDeleteCleanWorktreesRow, this.AutoDeleteCleanWorktreesDescription, autoDeleteEnabled);

        var checkoutSubmodulesRecursivelyEnabled = this.CheckoutSubmodulesByDefaultToggle.IsChecked == true;
        SetRowEnabled(this.CheckoutSubmodulesRecursivelyByDefaultRow, this.CheckoutSubmodulesRecursivelyByDefaultDescription, checkoutSubmodulesRecursivelyEnabled);

        var aggregateRepositoryEnabled = this.EnableAggregateRepositoryWorktreeHandlingToggle.IsChecked == true;
        SetRowEnabled(this.AggregateRepositoryMinimumSubmoduleCountRow, this.AggregateRepositoryMinimumSubmoduleCountDescription, aggregateRepositoryEnabled);
        SetRowEnabled(this.AggregateRepositoryPatternsRow, this.AggregateRepositoryPatternsDescription, aggregateRepositoryEnabled);

        var worktreeRootFolderEnabled = this.UseWorktreeRootFolderToggle.IsChecked == true;
        SetRowEnabled(this.WorktreeRootFolderRow, this.WorktreeRootFolderDescription, worktreeRootFolderEnabled);
    }

    private static void SetRowEnabled(Panel row, TextBlock description, bool enabled)
    {
        row.IsEnabled = enabled;
        row.Opacity = enabled ? 1.0 : 0.5;
        description.Opacity = enabled ? 1.0 : 0.5;
    }

    private void OnShiftEnterToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.UseShiftEnterForNewlineChanged?.Invoke(this, this.ShiftEnterToggle.IsChecked == true);
    }

    private void OnBrowseDefaultRootFolderClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose a default root folder for new sessions",
            InitialDirectory = Directory.Exists(this.DefaultRootFolderBox.Text)
                ? this.DefaultRootFolderBox.Text
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };

        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
        {
            return;
        }

        this.DefaultRootFolderBox.Text = dialog.FolderName;
        this.DefaultRootFolderChanged?.Invoke(this, dialog.FolderName);
    }

    private void OnShowWorktreeGlyphToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.ShowWorktreeGlyphChanged?.Invoke(this, this.ShowWorktreeGlyphToggle.IsChecked == true);
    }

    private void OnWorktreeToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.UseWorktreeByDefaultChanged?.Invoke(this, this.WorktreeToggle.IsChecked == true);
    }

    private void OnCheckoutSubmodulesByDefaultToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateWorktreeSettingsCascade();

        if (this.suppressChangeEvents)
        {
            return;
        }

        this.CheckoutSubmodulesByDefaultChanged?.Invoke(this, this.CheckoutSubmodulesByDefaultToggle.IsChecked == true);
    }

    private void OnCheckoutSubmodulesRecursivelyByDefaultToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.CheckoutSubmodulesRecursivelyByDefaultChanged?.Invoke(this, this.CheckoutSubmodulesRecursivelyByDefaultToggle.IsChecked == true);
    }

    private void OnShowCostsToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.ShowCostsChanged?.Invoke(this, this.ShowCostsToggle.IsChecked == true);
    }

    private void OnModelTierMinimumSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        var tag = (string)((ComboBoxItem)this.ModelTierMinimumCombo.SelectedItem).Tag;
        this.ModelTierGlyphMinimumTierChanged?.Invoke(this, Enum.Parse<ModelTier>(tag));
    }

    private void OnHaikuColorSwatchClicked(object? sender, string hex) => this.ModelTierGlyphHaikuColorChanged?.Invoke(this, hex);

    private void OnSonnetColorSwatchClicked(object? sender, string hex) => this.ModelTierGlyphSonnetColorChanged?.Invoke(this, hex);

    private void OnOpusColorSwatchClicked(object? sender, string hex) => this.ModelTierGlyphOpusColorChanged?.Invoke(this, hex);

    private void OnFableColorSwatchClicked(object? sender, string hex) => this.ModelTierGlyphFableColorChanged?.Invoke(this, hex);

    private void OnDisableMouseCopyToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.DisableMouseCopyChanged?.Invoke(this, this.DisableMouseCopyToggle.IsChecked == true);
    }

    private void OnRemapCtrlZForUndoToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.RemapCtrlZForUndoChanged?.Invoke(this, this.RemapCtrlZForUndoToggle.IsChecked == true);
    }

    private void OnDeleteWorktreesOnSessionDeleteToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateWorktreeSettingsCascade();

        if (this.suppressChangeEvents)
        {
            return;
        }

        this.DeleteWorktreesOnSessionDeleteChanged?.Invoke(this, this.DeleteWorktreesOnSessionDeleteToggle.IsChecked == true);
    }

    private void OnRequireCleanWorktreesBeforeDeletionToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateWorktreeSettingsCascade();

        if (this.suppressChangeEvents)
        {
            return;
        }

        this.RequireCleanWorktreesBeforeDeletionChanged?.Invoke(this, this.RequireCleanWorktreesBeforeDeletionToggle.IsChecked == true);
    }

    private void OnAutoDeleteCleanWorktreesToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.AutoDeleteCleanWorktreesChanged?.Invoke(this, this.AutoDeleteCleanWorktreesToggle.IsChecked == true);
    }

    private void OnAutoCloseWorktreeDeletionProgressWindowToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.AutoCloseWorktreeDeletionProgressWindowChanged?.Invoke(this, this.AutoCloseWorktreeDeletionProgressWindowToggle.IsChecked == true);
    }

    private void OnUseWorktreeRootFolderToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateWorktreeSettingsCascade();

        if (this.suppressChangeEvents)
        {
            return;
        }

        this.UseWorktreeRootFolderChanged?.Invoke(this, this.UseWorktreeRootFolderToggle.IsChecked == true);
    }

    private void OnBrowseWorktreeRootFolderClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose a shared folder for all worktrees",
            InitialDirectory = Directory.Exists(this.WorktreeRootFolderBox.Text)
                ? this.WorktreeRootFolderBox.Text
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };

        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
        {
            return;
        }

        this.WorktreeRootFolderBox.Text = dialog.FolderName;
        this.WorktreeRootFolderChanged?.Invoke(this, dialog.FolderName);
    }

    private void OnEnableAggregateRepositoryWorktreeHandlingToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateWorktreeSettingsCascade();

        if (this.suppressChangeEvents)
        {
            return;
        }

        this.EnableAggregateRepositoryWorktreeHandlingChanged?.Invoke(this, this.EnableAggregateRepositoryWorktreeHandlingToggle.IsChecked == true);
    }

    /// <summary>
    /// Rejects anything but digits as the keystroke happens (rather than validating after the
    /// fact) - simplest way to keep AggregateRepositoryMinimumSubmoduleCountBox from ever holding
    /// non-numeric text in the first place.
    /// </summary>
    private void OnAggregateRepositoryMinimumSubmoduleCountPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsAsciiDigit);
    }

    /// <summary>
    /// Parses on LostFocus (rather than per-keystroke) so a momentarily-empty box while the user is
    /// retyping doesn't fire a spurious 0 - invalid/empty input reverts the box to the last
    /// persisted value instead of raising AggregateRepositoryMinimumSubmoduleCountChanged at all.
    /// </summary>
    private void OnAggregateRepositoryMinimumSubmoduleCountLostFocus(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        if (int.TryParse(this.AggregateRepositoryMinimumSubmoduleCountBox.Text, out var count) && count >= 0)
        {
            this.lastPersistedAggregateRepositoryMinimumSubmoduleCount = count;
            this.AggregateRepositoryMinimumSubmoduleCountChanged?.Invoke(this, count);
        }
        else
        {
            this.suppressChangeEvents = true;
            this.AggregateRepositoryMinimumSubmoduleCountBox.Text = this.lastPersistedAggregateRepositoryMinimumSubmoduleCount.ToString();
            this.suppressChangeEvents = false;
        }
    }

    private void OnAggregateRepositoryPatternsTextChanged(object sender, EventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        var patterns = this.AggregateRepositoryPatternsBox.Text
            .Split('\n')
            .Select(pattern => pattern.Trim())
            .Where(pattern => pattern.Length > 0)
            .ToList();

        this.AggregateRepositoryPatternsChanged?.Invoke(this, patterns);
    }

    private void OnPermissionModeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        var tag = (string)((ComboBoxItem)this.PermissionModeCombo.SelectedItem).Tag;
        this.DefaultPermissionModeChanged?.Invoke(this, Enum.Parse<ClaudePermissionMode>(tag));
    }

    /// <summary>
    /// Swaps which section StackPanel is visible - only one is ever shown at a time, same
    /// left-nav-picks-a-page pattern as Visual Studio's Options dialog.
    /// </summary>
    private void OnSectionListSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedTag = (string?)(this.SectionList.SelectedItem as ListBoxItem)?.Tag;

        this.AppearanceSection.Visibility = selectedTag == "Appearance" ? Visibility.Visible : Visibility.Collapsed;
        this.GeneralSection.Visibility = selectedTag == "General" ? Visibility.Visible : Visibility.Collapsed;
        this.SessionsSection.Visibility = selectedTag == "Sessions" ? Visibility.Visible : Visibility.Collapsed;
        this.WorktreesSection.Visibility = selectedTag == "Worktrees" ? Visibility.Visible : Visibility.Collapsed;
        this.AggregateRepositoriesSection.Visibility = selectedTag == "AggregateRepositories" ? Visibility.Visible : Visibility.Collapsed;
        this.TerminalSection.Visibility = selectedTag == "Terminal" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnThemeRadioChecked(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        var theme = sender switch
        {
            var s when s == this.DarkLowContrastThemeRadio => AppTheme.DarkLowContrast,
            var s when s == this.LightThemeRadio => AppTheme.Light,
            _ => AppTheme.Dark,
        };

        this.ThemeChanged?.Invoke(this, theme);
    }

    private RadioButton GetThemeRadio(AppTheme theme) => theme switch
    {
        AppTheme.DarkLowContrast => this.DarkLowContrastThemeRadio,
        AppTheme.Light => this.LightThemeRadio,
        _ => this.DarkThemeRadio,
    };
}
