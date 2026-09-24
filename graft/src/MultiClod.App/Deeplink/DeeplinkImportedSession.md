# src/MultiClod.App/Deeplink/DeeplinkImportedSession.cs

- DeeplinkImportedSession · class · L8-L16 — public sealed record DeeplinkImportedSession(
- DisplayLabel · variable · L15-L15 — public string DisplayLabel => this.AiTitle ?? this.Cwd ?? this.SessionId.ToString();
- ClassifiedImportContents · class · L22-L27 — public sealed record ClassifiedImportContents(
- HasContent · variable · L26-L26 — public bool HasContent => this.Sessions.Count > 0 || this.OtherFilePaths.Count > 0;
