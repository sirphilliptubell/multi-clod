# src/MultiClod.App/Import/ClaudeSessionSearchResult.cs

- ClaudeSessionSearchResult · class · L9-L20 — internal sealed record ClaudeSessionSearchResult(
- SummaryOrSessionId · variable · L19-L19 — public string SummaryOrSessionId => this.Summary is { Length: > 0 } ? this.Summary : this.ParentSessionId.ToString();
