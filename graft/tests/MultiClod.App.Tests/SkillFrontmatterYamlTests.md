# tests/MultiClod.App.Tests/SkillFrontmatterYamlTests.cs

- SkillFrontmatterYamlTests · class · L8-L161 — public sealed class SkillFrontmatterYamlTests
- TryParse_NoFrontmatter_ReturnsFalseAndWholeTextAsBody · method · L10-L19 — [Test]
- TryParse_EmptyBlock_ReturnsEmptyMapping · method · L21-L30 — [Test]
- TryParse_NonMappingRoot_ReturnsFalseButRawBlockPopulated · method · L32-L41 — [Test]
- TryParse_InvalidYaml_ReturnsFalseButRawBlockPopulated · method · L43-L51 — [Test]
- TryParse_UnterminatedFrontmatter_TreatsRestAsBlockWithEmptyBody · method · L53-L61 — [Test]
- TryParse_NameAndDescription_ParsesBoth · method · L63-L71 — [Test]
- TryParse_DuplicateKeys_TreatedAsParseFailure · method · L73-L84 — [Test]
- TryParse_ListValuedAllowedTools_ParsesAsList · method · L86-L93 — [Test]
- Serialize_EditingExistingField_PreservesOriginalKeyOrder · method · L95-L111 — [Test]
- Serialize_NewlyAddedKey_AppendedAtEnd · method · L113-L125 — [Test]
- Serialize_AllowedTools_FourOrFewer_WritesFlatString · method · L127-L136 — [Test]
- Serialize_AllowedTools_FiveOrMore_WritesYamlList · method · L138-L149 — [Test]
- Serialize_RoundTrip_UnrecognizedKeysSurvive · method · L151-L160 — [Test]
