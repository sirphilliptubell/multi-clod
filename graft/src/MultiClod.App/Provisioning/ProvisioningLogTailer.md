# src/MultiClod.App/Provisioning/ProvisioningLogTailer.cs

- ProvisioningLogTailerState · enum · L8-L12 — public enum ProvisioningLogTailerState
- ProvisioningLogTailer · class · L24-L148 — public sealed class ProvisioningLogTailer : IDisposable
- ProvisioningLogTailer · method · L41-L47 — public ProvisioningLogTailer(string filePath)
- State · variable · L53-L53 — public ProvisioningLogTailerState State { get; private set; } = ProvisioningLogTailerState.WaitingForFile;
- OnWatcherStateChanged · method · L55-L65 — private void OnWatcherStateChanged(FileWatchState state)
- StartTailing · method · L67-L73 — private void StartTailing()
- ScheduleRead · method · L75-L81 — private void ScheduleRead()
- ReadNewLines · method · L83-L123 — private void ReadNewLines()
- ExtractCompleteLines · method · L125-L130 — private IReadOnlyList<string> ExtractCompleteLines()
- SetState · method · L132-L136 — private void SetState(ProvisioningLogTailerState state)
- Dispose · method · L138-L147 — public void Dispose()
