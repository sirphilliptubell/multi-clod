# src/MultiClod.App/Provisioning/SessionProvisioningService.cs

- ProvisioningOutcome · enum · L9-L14 — public enum ProvisioningOutcome
- SessionProvisioningService · class · L32-L231 — public sealed class SessionProvisioningService : IDisposable
- Start · method · L48-L65 — public void Start(
- StartSubmoduleOnlyRetry · method · L72-L81 — public void StartSubmoduleOnlyRetry(Guid sessionId, string workingDirectory, bool recursive, string logPath)
- Cancel · method · L88-L97 — public void Cancel(Guid sessionId)
- IsProvisioning · method · L99-L105 — public bool IsProvisioning(Guid sessionId)
- Dispose · method · L107-L126 — public void Dispose()
- RegisterJob · method · L128-L144 — private CancellationTokenSource? RegisterJob(Guid sessionId)
- RunFullPipelineAsync · method · L146-L192 — private async Task RunFullPipelineAsync(
- RunSubmoduleOnlyAsync · method · L194-L208 — private async Task RunSubmoduleOnlyAsync(Guid sessionId, string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RunSubmoduleUpdateAsync · method · L210-L217 — private Task<int> RunSubmoduleUpdateAsync(string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RemoveJob · method · L219-L225 — private void RemoveJob(Guid sessionId)
- Complete · method · L227-L230 — private void Complete(Guid sessionId, ProvisioningOutcome outcome)
