# src/MultiClod.App/SessionLog/Rendering/MessageTextRowViewModel.cs

- MessageTextRowViewModel · class · L12-L29 — public sealed class MessageTextRowViewModel : TranscriptRowViewModel
- MessageTextRowViewModel · method · L17-L22 — public MessageTextRowViewModel(TranscriptRowCategory category, JsonElement lineRoot, string previewText)
- SummaryText · variable · L24-L24 — public override string SummaryText => TranscriptSummary.WithTimestamp(this.Timestamp, TextPreview.Truncate(this.previewText));
- ExpandedBodyText · variable · L26-L26 — public override string ExpandedBodyText => this.previewText;
- CopyableJson · variable · L28-L28 — public override string CopyableJson => TranscriptJsonFormatting.Format(this.lineRoot);
