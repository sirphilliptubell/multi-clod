# src/MultiClod.App/SessionLog/DirectoryExistenceWatcher.cs

- DirectoryExistenceWatcher · class · L12-L58 — public sealed class DirectoryExistenceWatcher : IDisposable
- DirectoryExistenceWatcher · method · L22-L33 — private DirectoryExistenceWatcher(Func<bool> existsCheck, Action onExists)
- ForDirectory · method · L35-L36 — public static DirectoryExistenceWatcher ForDirectory(string path, Action onExists) =>
- ForFile · method · L38-L39 — public static DirectoryExistenceWatcher ForFile(string path, Action onExists) =>
- Poll · method · L41-L55 — private void Poll(object? state)
- Dispose · method · L57-L57 — public void Dispose() => this.timer.Dispose();
