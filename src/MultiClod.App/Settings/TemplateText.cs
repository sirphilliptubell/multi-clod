using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace MultiClod.App.Settings;

/// <summary>
/// A TextBlock for use in a control template that screen readers can still read. WPF leaves
/// ordinary ones out, assuming that the control itself conveys their text.
/// </summary>
public class TemplateText : TextBlock
{
    protected override AutomationPeer OnCreateAutomationPeer() => new Peer(this);

    private sealed class Peer(TemplateText owner) : TextBlockAutomationPeer(owner)
    {
        protected override bool IsControlElementCore() => this.Owner is TemplateText { IsVisible: true };
    }
}
