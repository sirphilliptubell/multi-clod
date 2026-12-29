using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using MultiClod.App.ClaudeSettings;
using MultiClod.App.Native;

namespace MultiClod.App.Settings;

/// <summary>
/// Canvas content for the Settings section's Claude page: settings that live in Claude Code's own
/// user-level settings.json. Unlike SettingsView it saves directly through its store instead of
/// raising events, because every save here can fail or be declined, and the controls then have to
/// go back to what the file actually says.
/// </summary>
public partial class ClaudeSettingsView : UserControl
{
    private ClaudeUserSettingsStore? store;

    // Set while the controls are being filled in from the file, so that doesn't count as the user
    // choosing something.
    private bool suppressChangeEvents;

    // Set for the duration of a save, including its confirmation dialog - closing that dialog
    // re-activates the window, which would otherwise trigger a Reload in the middle of it.
    private bool isSaving;

    // "Custom..." has been picked, or its number edited, but nothing committed yet.
    private bool hasPendingCustomRetention;

    // What the custom field was filled in with, to tell an actual edit from just passing through.
    private string initialCustomText = string.Empty;

    public ClaudeSettingsView()
    {
        this.InitializeComponent();
        this.CustomRetentionBox.TextChanged += this.OnCustomRetentionTextChanged;
    }

    internal void Initialize(ClaudeUserSettingsStore settingsStore)
    {
        this.store = settingsStore;
        this.FilePathText.Text = settingsStore.FilePath;
    }

    /// <summary>
    /// Re-reads the file and shows what it says now. Does nothing while the user is part-way
    /// through a change, so returning to the window doesn't discard what they typed.
    /// </summary>
    internal void Reload()
    {
        if (this.store is null || this.isSaving || this.hasPendingCustomRetention)
        {
            return;
        }

        this.Show(this.store.Load());
    }

    /// <summary>
    /// Called before the page is hidden: leaving it also leaves the custom field, so a valid
    /// number there is saved and anything else is dropped.
    /// </summary>
    internal void CommitPendingEdit()
    {
        this.CommitCustomRetention();
        this.hasPendingCustomRetention = false;
    }

    private void Show(ClaudeUserSettingsSnapshot snapshot, string? saveError = null)
    {
        this.suppressChangeEvents = true;
        this.hasPendingCustomRetention = false;

        this.SettingsFields.IsEnabled = snapshot.Error is null;
        this.SettingsFields.Opacity = snapshot.Error is null ? 1.0 : 0.5;

        var messages = new List<string>();
        if (saveError is not null)
        {
            messages.Add($"Your change was not saved. {saveError}");
        }

        if (snapshot.Error is not null)
        {
            if (snapshot.Error != saveError)
            {
                messages.Add(snapshot.Error);
            }

            messages.Add("These settings can't be changed here until the file is fixed.");
        }

        this.ErrorText.Text = string.Join(Environment.NewLine, messages);
        this.ErrorPanel.Visibility = messages.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

        this.ShowRetention(snapshot);
        this.ShowPermissionMode(snapshot);
        this.suppressChangeEvents = false;
    }

    private void ShowRetention(ClaudeUserSettingsSnapshot snapshot)
    {
        var retention = snapshot.Retention;
        var items = this.RetentionCombo.Items;
        items.Clear();
        this.CustomRetentionError.Visibility = Visibility.Collapsed;
        this.CustomRetentionRow.Visibility = Visibility.Collapsed;
        this.initialCustomText = retention.Days?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        this.CustomRetentionBox.Text = this.initialCustomText;

        // Tag is the choice an item stands for; null means "Custom...", and the invalid entry is
        // only ever shown, never saved.
        items.Add(new ComboBoxItem { Tag = SessionRetention.Default, Content = $"Default ({SessionRetention.ClaudeDefaultDays} days)" });
        foreach (var days in SessionRetention.PresetDays)
        {
            items.Add(new ComboBoxItem { Tag = SessionRetention.FromDays(days), Content = $"{days} days" });
        }

        var customItem = new ComboBoxItem { Content = "Custom..." };
        items.Add(customItem);

        if (snapshot.Error is not null)
        {
            this.RetentionCombo.SelectedItem = null;
            return;
        }

        if (retention.InvalidText is { } invalidText)
        {
            items.Add(new ComboBoxItem { Tag = retention, Content = $"{invalidText} (not valid)" });
        }

        var match = items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Tag is SessionRetention choice && choice == retention);
        this.RetentionCombo.SelectedItem = match ?? customItem;
        if (match is null)
        {
            this.CustomRetentionRow.Visibility = Visibility.Visible;
        }
    }

    private void ShowPermissionMode(ClaudeUserSettingsSnapshot snapshot)
    {
        var items = this.PermissionModeCombo.Items;
        items.Clear();
        items.Add(new ComboBoxItem { Content = "Claude's built-in default" });
        foreach (var (value, name, description) in ClaudeGlobalPermissionMode.Known)
        {
            items.Add(new ComboBoxItem { Tag = value, Content = $"{name} ({description})" });
        }

        if (snapshot.Error is not null)
        {
            this.PermissionModeCombo.SelectedItem = null;
            return;
        }

        var current = ClaudeGlobalPermissionMode.Normalize(snapshot.DefaultPermissionMode);
        var match = items.Cast<ComboBoxItem>().FirstOrDefault(item => (string?)item.Tag == current);
        if (match is null)
        {
            match = new ComboBoxItem { Tag = current, Content = $"{current} (not recognized)" };
            items.Add(match);
        }

        this.PermissionModeCombo.SelectedItem = match;
    }

    private void OnRetentionSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents || this.RetentionCombo.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        this.CustomRetentionError.Visibility = Visibility.Collapsed;
        if (item.Tag is not SessionRetention retention)
        {
            this.hasPendingCustomRetention = true;
            this.CustomRetentionRow.Visibility = Visibility.Visible;

            // Deferred until the row has been laid out and the drop-down has finished closing,
            // which moves focus back to the combo box.
            this.Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
            {
                this.CustomRetentionBox.Focus();
                this.CustomRetentionBox.SelectAll();
            });
            return;
        }

        this.hasPendingCustomRetention = false;
        this.CustomRetentionRow.Visibility = Visibility.Collapsed;
        if (retention.InvalidText is null)
        {
            // Deferred so the drop-down is closed before a confirmation dialog can open over it.
            this.Dispatcher.BeginInvoke(DispatcherPriority.Input, () => this.SaveRetention(retention));
        }
    }

    private void OnCustomRetentionTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!this.suppressChangeEvents)
        {
            this.hasPendingCustomRetention = true;
        }
    }

    private void OnCustomRetentionKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            this.hasPendingCustomRetention = true;
            this.CommitCustomRetention(isExplicit: true);
        }
    }

    // Deferred: a confirmation dialog can't safely open in the middle of a focus change, and what
    // the user clicked instead (e.g. another period) should win if it replaced this edit.
    private void OnCustomRetentionLostFocus(object sender, RoutedEventArgs e) =>
        this.Dispatcher.BeginInvoke(DispatcherPriority.Input, () => this.CommitCustomRetention());

    private void CommitCustomRetention(bool isExplicit = false)
    {
        if (!this.hasPendingCustomRetention || this.isSaving || this.store is null)
        {
            return;
        }

        // Picked "Custom..." and moved on without changing the number - nothing to save, so go
        // back to showing what's in effect.
        if (!isExplicit && this.CustomRetentionBox.Text == this.initialCustomText)
        {
            this.Show(this.store.Load());
            return;
        }

        if (!SessionRetention.TryParseCustom(this.CustomRetentionBox.Text, out var retention))
        {
            this.CustomRetentionError.Text = $"Enter a whole number of days from {SessionRetention.MinDays} to {SessionRetention.MaxDays}. Not saved.";
            this.CustomRetentionError.Visibility = Visibility.Visible;
            return;
        }

        this.SaveRetention(retention);
    }

    private void SaveRetention(SessionRetention retention)
    {
        this.Save(current => retention.IsShorterThan(current.Retention) && !this.ConfirmShorterRetention(retention)
            ? null
            : this.store!.SaveRetention(retention));
    }

    private void OnPermissionModeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (this.suppressChangeEvents || this.PermissionModeCombo.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        this.Save(current => (string?)item.Tag == ClaudeGlobalPermissionMode.Normalize(current.DefaultPermissionMode)
            ? null
            : this.store!.SaveDefaultPermissionMode((string?)item.Tag));
    }

    // Checks the file as it is right now (not as it was when the page was shown), lets the caller
    // decide and save, then shows whatever the file says afterwards - which also puts the controls
    // back if the save failed or was declined.
    private void Save(Func<ClaudeUserSettingsSnapshot, string?> save)
    {
        if (this.store is null || this.isSaving)
        {
            return;
        }

        this.isSaving = true;
        try
        {
            var current = this.store.Load();
            var error = current.Error ?? save(current);
            this.Show(this.store.Load(), error);
        }
        finally
        {
            this.isSaving = false;
        }
    }

    private bool ConfirmShorterRetention(SessionRetention retention)
    {
        var days = retention.Days ?? SessionRetention.ClaudeDefaultDays;
        var message = $"Keep session history for only {days} {(days == 1 ? "day" : "days")}?\n\n"
            + "The next time a Claude session starts, Claude may permanently delete session history older than that. "
            + "This includes sessions listed in Multi-Clod, which could then no longer be resumed.";
        return MessageBox.Show(Window.GetWindow(this)!, message, "Shorten Session History",
            MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) == MessageBoxResult.OK;
    }

    private void OnOpenFileClick(object sender, RoutedEventArgs e)
    {
        if (this.store is not null)
        {
            WindowsExplorer.OpenFile(this.store.FilePath);
        }
    }
}
