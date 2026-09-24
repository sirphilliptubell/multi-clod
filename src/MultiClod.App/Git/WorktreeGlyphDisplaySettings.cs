using System.ComponentModel;

namespace MultiClod.App.Git;

/// <summary>
/// Single app-wide "show the worktree glyph" flag, bound (via WorktreeGlyphVisibilityConverter)
/// from the session tree's glyph in MainWindow.xaml - a plain INotifyPropertyChanged singleton,
/// mirroring Costs\CostDisplaySettings, rather than plumbing this through every
/// SessionNodeViewModel instance. MainWindow.xaml.cs is the only writer: it seeds this from
/// AppSettings.ShowWorktreeGlyph at startup and updates it (plus persisting) whenever the Settings
/// toggle changes.
/// </summary>
public sealed class WorktreeGlyphDisplaySettings : INotifyPropertyChanged
{
    public static readonly WorktreeGlyphDisplaySettings Instance = new();

    private bool showGlyph = true;

    private WorktreeGlyphDisplaySettings()
    {
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool ShowGlyph
    {
        get => this.showGlyph;
        set
        {
            if (this.showGlyph == value)
            {
                return;
            }

            this.showGlyph = value;
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.ShowGlyph)));
        }
    }
}
