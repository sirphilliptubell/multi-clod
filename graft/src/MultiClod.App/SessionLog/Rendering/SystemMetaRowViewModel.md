# src/MultiClod.App/SessionLog/Rendering/SystemMetaRowViewModel.cs

- SystemMetaRowViewModel · class · L11-L39 — public sealed class SystemMetaRowViewModel : TranscriptRowViewModel
- SystemMetaRowViewModel · method · L16-L21 — public SystemMetaRowViewModel(JsonElement lineRoot, string typeValue)
- SummaryText · variable · L23-L23 — public override string SummaryText => TranscriptSummary.WithTimestamp(this.Timestamp, this.BuildBody());
- ExpandedBodyText · variable · L25-L25 — public override string ExpandedBodyText => this.BuildBody();
- CopyableJson · variable · L27-L27 — public override string CopyableJson => TranscriptJsonFormatting.Format(this.lineRoot);
- BuildBody · method · L29-L38 — private string BuildBody()
