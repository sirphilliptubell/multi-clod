# src/MultiClod.App/SessionLog/Rendering/ThinkingRowViewModel.cs

- ThinkingRowViewModel · class · L10-L27 — public sealed class ThinkingRowViewModel : TranscriptRowViewModel
- ThinkingRowViewModel · method · L15-L20 — public ThinkingRowViewModel(JsonElement lineRoot, string previewText)
- SummaryText · variable · L22-L22 — public override string SummaryText => TranscriptSummary.WithTimestamp(this.Timestamp, TextPreview.Truncate(this.previewText));
- ExpandedBodyText · variable · L24-L24 — public override string ExpandedBodyText => this.previewText;
- CopyableJson · variable · L26-L26 — public override string CopyableJson => TranscriptJsonFormatting.Format(this.lineRoot);
