# src/MultiClod.App/SessionLog/Rendering/ToolCallRowViewModel.cs

- ToolCallRowViewModel · class · L13-L106 — public sealed class ToolCallRowViewModel : TranscriptRowViewModel
- ToolCallRowViewModel · method · L21-L29 — public ToolCallRowViewModel(JsonElement toolUseLineRoot, string toolName, JsonElement? toolInput, string inputPreview, string? toolUseId = null)
- ToolName · variable · L31-L31 — public string ToolName { get; }
- ToolUseId · variable · L36-L36 — public string? ToolUseId { get; }
- IsPending · variable · L38-L38 — public bool IsPending { get; private set; } = true;
- IsError · variable · L40-L40 — public bool IsError { get; private set; }
- ApplyToolResult · method · L44-L53 — public void ApplyToolResult(JsonElement toolResultLineRoot, JsonElement? toolResultContent, bool isError)
- SummaryText · variable · L55-L67 — public override string SummaryText
- ExpandedBodyText · variable · L69-L91 — public override string ExpandedBodyText
- CopyableJson · variable · L93-L105 — public override string CopyableJson
