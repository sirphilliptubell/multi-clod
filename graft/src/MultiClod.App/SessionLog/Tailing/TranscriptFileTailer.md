# src/MultiClod.App/SessionLog/Tailing/TranscriptFileTailer.cs

- TranscriptTailerState · enum · L13-L18 — public enum TranscriptTailerState
- TranscriptFileTailer · class · L29-L182 — public sealed class TranscriptFileTailer : IDisposable
- TranscriptFileTailer · method · L46-L56 — public TranscriptFileTailer(string filePath)
- State · variable · L68-L68 — public TranscriptTailerState State { get; private set; } = TranscriptTailerState.WaitingForDirectory;
- OnWatcherStateChanged · method · L73-L89 — private void OnWatcherStateChanged(FileWatchState state)
- StartTailing · method · L91-L99 — private void StartTailing()
- ScheduleRead · method · L101-L107 — private void ScheduleRead()
- ReadNewLines · method · L109-L156 — private void ReadNewLines()
- ExtractCompleteLines · method · L159-L164 — private IReadOnlyList<string> ExtractCompleteLines()
- SetState · method · L166-L170 — private void SetState(TranscriptTailerState state)
- Dispose · method · L172-L181 — public void Dispose()
