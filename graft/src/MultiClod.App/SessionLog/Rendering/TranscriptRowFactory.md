# src/MultiClod.App/SessionLog/Rendering/TranscriptRowFactory.cs

- TranscriptRowFactory · class · L13-L170 — public sealed class TranscriptRowFactory
- ProcessLine · method · L23-L33 — public IReadOnlyList<TranscriptRowViewModel> ProcessLine(string rawLine)
- ProcessLineCore · method · L35-L54 — private IReadOnlyList<TranscriptRowViewModel> ProcessLineCore(string rawLine)
- ProcessMessageEntry · method · L56-L98 — private IReadOnlyList<TranscriptRowViewModel> ProcessMessageEntry(JsonElement lineRoot, TranscriptRowCategory category)
- ComputeLineCost · method · L100-L109 — private static LineCostDisplay ComputeLineCost(JsonElement lineRoot)
- ProcessContentBlock · method · L113-L126 — private TranscriptRowViewModel? ProcessContentBlock(JsonElement lineRoot, TranscriptRowCategory category, JsonElement block)
- ProcessToolUse · method · L128-L142 — private ToolCallRowViewModel ProcessToolUse(JsonElement lineRoot, JsonElement block)
- ProcessToolResult · method · L144-L162 — private TranscriptRowViewModel? ProcessToolResult(JsonElement lineRoot, JsonElement block)
- GetString · method · L164-L169 — private static string GetString(JsonElement element, string propertyName) =>
