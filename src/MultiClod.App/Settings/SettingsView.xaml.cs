using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using MultiClod.App.ClaudeSettings;
using MultiClod.App.Deeplink;
using MultiClod.App.Persistence;
using MultiClod.App.Theming;

namespace MultiClod.App.Settings;

/// <summary>
/// Canvas content for the Settings section's Multi-Clod page (Claude's own settings are on
/// ClaudeSettingsView): toggles/fields in categories, applied
/// immediately (no separate Save step, unlike MarkdownEditorView) - each one is just a persisted
/// value, not an edit a user could accidentally lose. New settings are added here as more controls
/// bound to AppSettings properties, same pattern as the ones below, each in a SettingItem so that
/// SettingsPageLayout can show it with its category and find it in a search.
/// </summary>
public partial class SettingsView : UserControl
{
    // Set while LoadSettings itself is applying the persisted value, so that doesn't re-fire
    // the *Changed events below as if the user had just changed something.
    private bool suppressChangeEvents;

    // Edited in place rather than replaced: given a new list, WPF stops reporting the unchanged
    // rows to screen readers.
    private readonly ObservableCollection<string> trustedServers = new();

    public SettingsView()
    {
        this.InitializeComponent();
        this.TrustedServersList.ItemsSource = this.trustedServers;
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
    /// Raised only in response to the user picking (or clearing) the shared worktrees parent
    /// folder - MainWindow persists it.
    /// </summary>
    internal event EventHandler<string?>? WorktreesRootFolderChanged;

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
    /// Raised only in response to the user changing the subscription toggle or start day, with the
    /// new (enabled, day) pair - MainWindow persists it and pushes it to the status strip.
    /// </summary>
    internal event EventHandler<(bool Enabled, int Day)>? SubscriptionPeriodChanged;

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
    /// Raised only in response to the user actually flipping the toggle - MainWindow persists it
    /// and starts/stops the CLAUDE.md backup service.
    /// </summary>
    internal event EventHandler<bool>? BackUpClaudeMdChanged;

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
    /// Raised with the whole new list when the user adds or removes a trusted server - MainWindow
    /// persists it, and reads it for each incoming deeplink.
    /// </summary>
    internal event EventHandler<IReadOnlyList<string>>? TrustedDeeplinkServersChanged;

    internal void FocusSearch() => this.PageLayout.FocusSearch();

    /// <summary>Called when the page is hidden, so it opens unfiltered the next time.</summary>
    internal void ClearSearch() => this.PageLayout.ClearSearch();

    internal void LoadSettings(AppSettings settings)
    {
        this.suppressChangeEvents = true;
        this.ShiftEnterToggle.IsChecked = settings.UseShiftEnterForNewline;
        this.DefaultRootFolderBox.Text = settings.DefaultRootFolder ?? string.Empty;
        this.WorktreeToggle.IsChecked = settings.UseWorktreeByDefault;
        this.WorktreesRootFolderBox.Text = settings.WorktreesRootFolder ?? string.Empty;
        this.ShowCostsToggle.IsChecked = settings.ShowCosts;
        this.SubscriptionPeriodToggle.IsChecked = settings.SubscriptionPeriodEnabled;
        if (this.SubscriptionDayCombo.Items.Count == 0)
        {
            for (var day = 1; day <= 31; day++)
            {
                this.SubscriptionDayCombo.Items.Add(day);
            }
        }

        this.SubscriptionDayCombo.SelectedItem = Math.Clamp(settings.SubscriptionStartDay, 1, 31);
        this.UpdateSubscriptionDayRow();
        this.DisableMouseCopyToggle.IsChecked = settings.DisableMouseCopy;
        this.RemapCtrlZForUndoToggle.IsChecked = settings.RemapCtrlZForUndo;
        this.BackUpClaudeMdToggle.IsChecked = settings.BackUpClaudeMd;
        this.DeleteWorktreesOnSessionDeleteToggle.IsChecked = settings.DeleteWorktreesOnSessionDelete;
        this.RequireCleanWorktreesBeforeDeletionToggle.IsChecked = settings.RequireCleanWorktreesBeforeDeletion;
        this.AutoDeleteCleanWorktreesToggle.IsChecked = settings.AutoDeleteCleanWorktrees;

        this.PermissionModeCombo.SelectedIndex = settings.DefaultPermissionMode switch
        {
            ClaudePermissionMode.Manual => 1,
            ClaudePermissionMode.Auto => 2,
            ClaudePermissionMode.AcceptEdits => 3,
            ClaudePermissionMode.Plan => 4,
            ClaudePermissionMode.BypassPermissions => 5,
            _ => 0,
        };

        this.GetThemeRadio(settings.Theme).IsChecked = true;
        this.UpdateWorktreeSettingsCascade();
        this.ShowTrustedDeeplinkServers(settings.TrustedDeeplinkServers);
        this.suppressChangeEvents = false;
    }

    /// <summary>
    /// Also called on its own when the deeplink trust prompt adds a server, so leaves whatever the
    /// user is typing alone.
    /// </summary>
    internal void ShowTrustedDeeplinkServers(IReadOnlyList<string> servers)
    {
        foreach (var removed in this.trustedServers.Except(servers).ToList())
        {
            this.trustedServers.Remove(removed);
        }

        foreach (var added in servers.Except(this.trustedServers).ToList())
        {
            this.trustedServers.Add(added);
        }

        this.NoTrustedServersText.Visibility = servers.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnAddTrustedServerClick(object sender, RoutedEventArgs e) => this.AddTrustedServer();

    private void OnNewTrustedServerKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            this.AddTrustedServer();
        }
    }

    private void AddTrustedServer()
    {
        if (TrustedServer.TryParse(this.NewTrustedServerBox.Text) is not { } server)
        {
            this.TrustedServerErrorText.Text = @"Enter a server that starts with https://, http:// or \\. Wildcards and local folders can't be trusted.";
            this.TrustedServerErrorText.Visibility = Visibility.Visible;
            return;
        }

        this.TrustedServerErrorText.Visibility = Visibility.Collapsed;
        this.NewTrustedServerBox.Clear();
        this.ChangeTrustedServers(TrustedServerList.Add(this.trustedServers.ToList(), server));
    }

    private void OnRemoveTrustedServerClick(object sender, RoutedEventArgs e)
    {
        var removed = (string)((Button)sender).Tag;
        this.ChangeTrustedServers(this.trustedServers.Where(entry => entry != removed).ToList());
    }

    private void ChangeTrustedServers(IReadOnlyList<string> servers)
    {
        this.ShowTrustedDeeplinkServers(servers);
        this.TrustedDeeplinkServersChanged?.Invoke(this, servers);
    }

    /// <summary>
    /// Names the mode Claude's own user-level settings currently ask for in the permission mode
    /// option that defers to them.
    /// </summary>
    internal void SetClaudeGlobalPermissionMode(ClaudeUserSettingsSnapshot claudeSettings)
    {
        var current = claudeSettings switch
        {
            { Error: not null } => "couldn't be read",
            { DefaultPermissionMode: { } mode } => $"currently {ClaudeGlobalPermissionMode.GetName(mode)}",
            _ => "not set, so Claude's built-in default",
        };
        this.ClaudeDefaultModeItem.Content = $"Use Claude's global setting ({current})";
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

        SetRowEnabled(this.RequireCleanWorktreesRow, requireCleanEnabled);
        SetRowEnabled(this.AutoDeleteCleanWorktreesRow, autoDeleteEnabled);
    }

    private static void SetRowEnabled(SettingItem row, bool enabled)
    {
        row.IsEnabled = enabled;
        row.Opacity = enabled ? 1.0 : 0.5;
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

    private void OnBrowseWorktreesRootFolderClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose a shared parent folder for new worktrees",
            InitialDirectory = Directory.Exists(this.WorktreesRootFolderBox.Text)
                ? this.WorktreesRootFolderBox.Text
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };

        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
        {
            return;
        }

        this.WorktreesRootFolderBox.Text = dialog.FolderName;
        this.WorktreesRootFolderChanged?.Invoke(this, dialog.FolderName);
    }

    private void OnClearWorktreesRootFolderClick(object sender, RoutedEventArgs e)
    {
        this.WorktreesRootFolderBox.Text = string.Empty;
        this.WorktreesRootFolderChanged?.Invoke(this, null);
    }

    private void OnWorktreeToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.UseWorktreeByDefaultChanged?.Invoke(this, this.WorktreeToggle.IsChecked == true);
    }

    private void UpdateSubscriptionDayRow()
    {
        SetRowEnabled(this.SubscriptionDayRow, this.SubscriptionPeriodToggle.IsChecked == true);
    }

    private void RaiseSubscriptionPeriodChanged()
    {
        if (this.suppressChangeEvents || this.SubscriptionDayCombo.SelectedItem is not int day)
        {
            return;
        }

        this.SubscriptionPeriodChanged?.Invoke(this, (this.SubscriptionPeriodToggle.IsChecked == true, day));
    }

    private void OnSubscriptionPeriodToggleClick(object sender, RoutedEventArgs e)
    {
        this.UpdateSubscriptionDayRow();
        this.RaiseSubscriptionPeriodChanged();
    }

    private void OnSubscriptionDaySelectionChanged(object sender, SelectionChangedEventArgs e) =>
        this.RaiseSubscriptionPeriodChanged();

    private void OnShowCostsToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.ShowCostsChanged?.Invoke(this, this.ShowCostsToggle.IsChecked == true);
    }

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

    private void OnBackUpClaudeMdToggleClick(object sender, RoutedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        this.BackUpClaudeMdChanged?.Invoke(this, this.BackUpClaudeMdToggle.IsChecked == true);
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

    private void OnPermissionModeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents)
        {
            return;
        }

        var tag = (string)((ComboBoxItem)this.PermissionModeCombo.SelectedItem).Tag;
        this.DefaultPermissionModeChanged?.Invoke(this, Enum.Parse<ClaudePermissionMode>(tag));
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
