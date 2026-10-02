# src/MultiClod.App/Provisioning/SessionProvisioningService.cs

- ProvisioningOutcome · enum · L9-L14 — public enum ProvisioningOutcome
- SessionProvisioningService · class · L32-L256 — public sealed class SessionProvisioningService : IDisposable
- Start · method · L48-L65 — public void Start(
- StartFromRef · method · L73-L95 — public void StartFromRef(
- StartSubmoduleOnlyRetry · method · L102-L111 — public void StartSubmoduleOnlyRetry(Guid sessionId, string workingDirectory, bool recursive, string logPath)
- Cancel · method · L118-L127 — public void Cancel(Guid sessionId)
- IsProvisioning · method · L129-L135 — public bool IsProvisioning(Guid sessionId)
- Dispose · method · L137-L156 — public void Dispose()
- RegisterJob · method · L158-L174 — private CancellationTokenSource? RegisterJob(Guid sessionId)
- RunPipelineAsync · method · L176-L217 — private async Task RunPipelineAsync(
- RunSubmoduleOnlyAsync · method · L219-L233 — private async Task RunSubmoduleOnlyAsync(Guid sessionId, string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RunSubmoduleUpdateAsync · method · L235-L242 — private Task<int> RunSubmoduleUpdateAsync(string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RemoveJob · method · L244-L250 — private void RemoveJob(Guid sessionId)
- Complete · method · L252-L255 — private void Complete(Guid sessionId, ProvisioningOutcome outcome)
