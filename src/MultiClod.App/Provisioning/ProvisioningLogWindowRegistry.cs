using System.Windows;

namespace MultiClod.App.Provisioning;

/// <summary>
/// Tracks open ProvisioningLogWindows keyed by session id - mirrors DeeplinkImportWindowRegistry/
/// SessionLogWindowRegistry's keyed reuse-or-create-and-track pattern. Clicking a session that
/// already has a window open (e.g. re-selecting a Provisioning node) focuses it instead of opening
/// a duplicate tailer on the same file.
/// </summary>
internal sealed class ProvisioningLogWindowRegistry
{
    private readonly Dictionary<Guid, ProvisioningLogWindow> openWindows = new();

    public bool TryFocus(Guid sessionId)
    {
        if (!this.openWindows.TryGetValue(sessionId, out var existing))
        {
            return false;
        }

        if (existing.WindowState == WindowState.Minimized)
        {
            existing.WindowState = WindowState.Normal;
        }

        existing.Activate();
        return true;
    }

    public void Register(Guid sessionId, ProvisioningLogWindow window)
    {
        window.Closed += (_, _) => this.openWindows.Remove(sessionId);
        this.openWindows[sessionId] = window;
    }

    // Used by SessionProvisioningService's Completed handler to auto-close a still-open window on
    // success - a no-op if the user already closed it (the whole point of decoupling the window
    // from the job - see ProvisioningLogWindow's remarks).
    public bool TryGet(Guid sessionId, out ProvisioningLogWindow window) => this.openWindows.TryGetValue(sessionId, out window!);

    public void CloseAll()
    {
        foreach (var window in this.openWindows.Values.ToList())
        {
            window.Close();
        }
    }
}
