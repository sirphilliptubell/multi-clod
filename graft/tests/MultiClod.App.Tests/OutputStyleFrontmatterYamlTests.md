# tests/MultiClod.App.Tests/OutputStyleFrontmatterYamlTests.cs

- OutputStyleFrontmatterYamlTests · class · L8-L109 — public sealed class OutputStyleFrontmatterYamlTests
- TryParse_NoFrontmatter_ReturnsFalseAndWholeTextAsBody · method · L10-L19 — [Test]
- TryParse_NameDescriptionKeepCodingInstructions_ParsesAll · method · L21-L33 — [Test]
- TryParse_KeepCodingInstructionsOmitted_DefaultsToFalse · method · L35-L42 — [Test]
- Serialize_EditingExistingField_PreservesOriginalKeyOrder · method · L44-L58 — [Test]
- Serialize_NewlyAddedKey_AppendedAtEnd · method · L60-L72 — [Test]
- Serialize_RoundTrip_ForceForPluginSurvivesUnchanged · method · L78-L87 — [Test]
- TryParse_DuplicateKeys_TreatedAsParseFailure · method · L89-L97 — [Test]
- TryParse_NonMappingRoot_ReturnsFalseButRawBlockPopulated · method · L99-L108 — [Test]
