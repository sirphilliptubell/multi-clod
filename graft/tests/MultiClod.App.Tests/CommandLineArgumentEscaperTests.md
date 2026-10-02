# tests/MultiClod.App.Tests/CommandLineArgumentEscaperTests.cs

- CommandLineArgumentEscaperTests · class · L13-L97 — public sealed class CommandLineArgumentEscaperTests
- PlainText_IsJustWrappedInQuotes · method · L15-L19 — [Test]
- EmbeddedDoubleQuote_Throws · method · L21-L25 — [Test]
- TrailingBackslash_IsDoubled · method · L27-L31 — [Test]
- MidStringBackslash_IsLeftAlone · method · L33-L37 — [Test]
- CmdMetacharacters_AreLeftLiteralInsideQuotes · method · L39-L52 — [Test]
- Percent_TogglesOutOfQuotesWithCaretEscape · method · L54-L58 — [Test]
- PercentAtStart_StillProducesAValidToggle · method · L60-L64 — [Test]
- PercentAtEnd_StillProducesAValidToggle · method · L66-L70 — [Test]
- ConsecutivePercents_EachGetTheirOwnToggle · method · L72-L76 — [Test]
- RealNewlines_FlattenToLiteralBackslashN · method · L78-L84 — [Test]
- KitchenSink_CombinesEverythingWithoutThrowing · method · L86-L96 — [Test]
