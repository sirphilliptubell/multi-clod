# src/MultiClod.App/ClaudeSettings/ClaudeSettingsFile.cs

- SettingsIoException · class · L10-L16 — internal sealed class SettingsIoException : Exception
- SettingsIoException · method · L12-L15 — public SettingsIoException(string message, Exception inner)
- ClaudeSettingsFile · class · L24-L172 — internal sealed class ClaudeSettingsFile
- ClaudeSettingsFile · method · L28-L31 — public ClaudeSettingsFile(string? path = null)
- Path · variable · L33-L33 — public string Path { get; }
- ReadText · method · L37-L47 — public string ReadText()
- ReadDocument · method · L52-L62 — public JsonObject ReadDocument()
- Edit · method · L73-L83 — public bool Edit(Func<JsonObject, bool> edit)
- WriteAtomically · method · L88-L110 — private void WriteAtomically(string text)
- WriteOnce · method · L112-L144 — private void WriteOnce(string target, string text)
- ResolveLinkTarget · method · L146-L159 — private static string ResolveLinkTarget(string path)
- TryDelete · method · L161-L171 — private static void TryDelete(string path)
