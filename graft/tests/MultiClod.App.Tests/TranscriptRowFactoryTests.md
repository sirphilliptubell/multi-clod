# tests/MultiClod.App.Tests/TranscriptRowFactoryTests.cs

- TranscriptRowFactoryTests · class · L8-L158 — public sealed class TranscriptRowFactoryTests
- ProcessLine_UserPlainStringContent_ReturnsOneMessageTextRow · method · L10-L21 — [Test]
- ProcessLine_MalformedJson_ReturnsUnrecognizedRow · method · L23-L33 — [Test]
- ProcessLine_ValidJsonWithNoType_ReturnsUnrecognizedRow · method · L35-L44 — [Test]
- ProcessLine_UnfamiliarTopLevelType_ReturnsSystemMetaRowNotUnrecognized · method · L48-L58 — [Test]
- ProcessLine_ToolUseThenMatchingToolResult_MergesIntoOneRowInPlace · method · L60-L82 — [Test]
- ProcessLine_ToolResultWithErrorFlag_MarksRowAsError · method · L84-L98 — [Test]
- ProcessLine_OrphanToolResult_RendersDegradedRowInsteadOfDroppingData · method · L100-L114 — [Test]
- ProcessLine_AssistantWithMultipleContentBlocks_ReturnsOneRowPerBlock · method · L116-L129 — [Test]
- ProcessLine_UnknownContentBlockType_RendersFallbackRowInsteadOfDropping · method · L131-L142 — [Test]
- ProcessLine_ImageBlock_RendersPlaceholderInParentCategory · method · L144-L157 — [Test]
