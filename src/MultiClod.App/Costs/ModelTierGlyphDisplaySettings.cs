using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MultiClod.App.Costs;

/// <summary>
/// App-wide live-bindable settings for the session tree's model tier glyph (see ModelTierGlyph) -
/// copy of Git\WorktreeGlyphDisplaySettings' singleton pattern. MainWindow seeds this from
/// AppSettings at startup and pushes every later Settings change into it directly; every glyph in
/// the tree binds against this one instance, so a change here is the entire live-push.
/// </summary>
public sealed class ModelTierGlyphDisplaySettings : INotifyPropertyChanged
{
    public static readonly ModelTierGlyphDisplaySettings Instance = new();

    private ModelTier minimumTierToShow = ModelTier.Opus;
    private string haikuColorHex = "#3FB950";
    private string sonnetColorHex = "#D9A93A";
    private string opusColorHex = "#D08B2C";
    private string fableColorHex = "#E5484D";

    private ModelTierGlyphDisplaySettings()
    {
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    // A session's LastModelTier below this is never shown at all - see ModelTierGlyphVisibilityConverter.
    public ModelTier MinimumTierToShow
    {
        get => this.minimumTierToShow;
        set => this.SetField(ref this.minimumTierToShow, value);
    }

    public string HaikuColorHex
    {
        get => this.haikuColorHex;
        set => this.SetField(ref this.haikuColorHex, value);
    }

    public string SonnetColorHex
    {
        get => this.sonnetColorHex;
        set => this.SetField(ref this.sonnetColorHex, value);
    }

    public string OpusColorHex
    {
        get => this.opusColorHex;
        set => this.SetField(ref this.opusColorHex, value);
    }

    public string FableColorHex
    {
        get => this.fableColorHex;
        set => this.SetField(ref this.fableColorHex, value);
    }

    public string ColorHexFor(ModelTier tier) => tier switch
    {
        ModelTier.Haiku => this.haikuColorHex,
        ModelTier.Sonnet => this.sonnetColorHex,
        ModelTier.Opus => this.opusColorHex,
        _ => this.fableColorHex,
    };

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return;
        }

        field = value;
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
