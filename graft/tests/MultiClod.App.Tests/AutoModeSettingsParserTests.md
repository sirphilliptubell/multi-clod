# tests/MultiClod.App.Tests/AutoModeSettingsParserTests.cs

- AutoModeSettingsParserTests · class · L9-L78 — public sealed class AutoModeSettingsParserTests
- Parse · method · L11-L11 — private static AutoModeSettings Parse(string json) => AutoModeSettingsParser.Parse(JsonKeyPathEditor.Parse(json));
- NoAutoMode_AllListsEmpty_NothingOn · method · L13-L24 — [Test]
- ExistingValues_AreSplitByList · method · L26-L35 — [Test]
- DefaultsMarker_BecomesFlag_NotRow_AndIndicesStayStored · method · L37-L45 — [Test]
- NonStringEntry_IsReadOnlyRow · method · L47-L56 — [Test]
- JsonNullAutoModeOrList_IsTreatedAsAbsent · method · L58-L66 — [Test]
- UnexpectedTypes_AreRejected · method · L68-L77 — [Test]
