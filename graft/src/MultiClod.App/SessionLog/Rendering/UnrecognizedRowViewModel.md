# src/MultiClod.App/SessionLog/Rendering/UnrecognizedRowViewModel.cs

- UnrecognizedRowViewModel · class · L11-L30 — public sealed class UnrecognizedRowViewModel : TranscriptRowViewModel
- UnrecognizedRowViewModel · method · L16-L21 — public UnrecognizedRowViewModel(string rawText, JsonElement? validJsonWithNoType)
- SummaryText · variable · L23-L23 — public override string SummaryText => TranscriptSummary.WithTimestamp(this.Timestamp, TextPreview.Truncate(this.rawText));
- ExpandedBodyText · variable · L25-L25 — public override string ExpandedBodyText => this.rawText;
- CopyableJson · variable · L27-L29 — public override string CopyableJson => this.validJsonWithNoType is { } root
