using System.Windows;
using System.Windows.Controls;

namespace MultiClod.App.Costs;

public partial class ModelTierGlyph : UserControl
{
    public static readonly DependencyProperty TierProperty =
        DependencyProperty.Register(nameof(Tier), typeof(ModelTier?), typeof(ModelTierGlyph), new PropertyMetadata(null));

    public ModelTierGlyph()
    {
        this.InitializeComponent();
    }

    public ModelTier? Tier
    {
        get => (ModelTier?)this.GetValue(TierProperty);
        set => this.SetValue(TierProperty, value);
    }
}
