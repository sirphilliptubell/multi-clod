# src/MultiClod.App/Persistence/SessionRecord.cs

- SessionRecord · class · L9-L53 — public sealed class SessionRecord
- Id · variable · L11-L11 — public required Guid Id { get; init; }
- ClaudeSessionId · variable · L13-L13 — public required Guid ClaudeSessionId { get; init; }
- Name · variable · L15-L15 — public required string Name { get; set; }
- WorkingDirectory · variable · L17-L17 — public required string WorkingDirectory { get; set; }
- HasBeenStarted · variable · L19-L19 — public bool HasBeenStarted { get; set; }
- DetectedTitle · variable · L25-L25 — public string? DetectedTitle { get; set; }
- LastActivity · variable · L34-L34 — public SessionActivity LastActivity { get; set; }
- ProvisioningState · variable · L40-L40 — public SessionProvisioningState ProvisioningState { get; set; }
- ProvisioningLogPath · variable · L46-L46 — public string? ProvisioningLogPath { get; set; }
- ProvisioningCheckoutRecursive · variable · L52-L52 — public bool ProvisioningCheckoutRecursive { get; set; }
