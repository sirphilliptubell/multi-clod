# src/MultiClod.App/Persistence/SessionStore.cs

- SessionStore · class · L11-L197 — public sealed class SessionStore
- SessionStore · method · L27-L37 — public SessionStore(string? dataDirectoryOverride = null)
- Load · method · L44-L65 — public SessionsFile Load()
- ScheduleSave · method · L71-L78 — public void ScheduleSave(SessionsFile snapshot)
- Flush · method · L84-L99 — public void Flush()
- OnDebounceElapsed · method · L101-L114 — private void OnDebounceElapsed(object? state)
- TryLoadFile · method · L116-L123 — private SessionsFile? TryLoadFile(string path)
- WriteWithBackupRotation · method · L125-L148 — private void WriteWithBackupRotation(SessionsFile file)
- NextBackupPath · method · L150-L169 — private string NextBackupPath(DateTime now)
- PruneOldBackups · method · L171-L184 — private void PruneOldBackups()
- EnumerateBackupsNewestFirst · method · L186-L196 — private IEnumerable<string> EnumerateBackupsNewestFirst()
