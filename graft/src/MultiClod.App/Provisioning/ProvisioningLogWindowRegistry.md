# src/MultiClod.App/Provisioning/ProvisioningLogWindowRegistry.cs

- ProvisioningLogWindowRegistry · class · L11-L49 — internal sealed class ProvisioningLogWindowRegistry
- TryFocus · method · L15-L29 — public bool TryFocus(Guid sessionId)
- Register · method · L31-L35 — public void Register(Guid sessionId, ProvisioningLogWindow window)
- TryGet · method · L40-L40 — public bool TryGet(Guid sessionId, out ProvisioningLogWindow window) => this.openWindows.TryGetValue(sessionId, out window!);
- CloseAll · method · L42-L48 — public void CloseAll()
