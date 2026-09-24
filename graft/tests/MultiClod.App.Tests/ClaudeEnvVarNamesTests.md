# tests/MultiClod.App.Tests/ClaudeEnvVarNamesTests.cs

- ClaudeEnvVarNamesTests · class · L8-L63 — public sealed class ClaudeEnvVarNamesTests
- IsRelevant_KnownPrefix_ReturnsTrue · method · L10-L16 — [Test]
- IsRelevant_ExactNameWithoutSharedPrefix_ReturnsTrue · method · L18-L23 — [Test]
- IsRelevant_UnrelatedVariable_ReturnsFalse · method · L25-L30 — [Test]
- IsRelevant_IsCaseInsensitive · method · L32-L37 — [Test]
- IsSecretLike_KeyTokenSecretAuthNames_ReturnsTrue · method · L39-L46 — [Test]
- IsSecretLike_NonSecretPathWithKeySubstring_StillReturnsTrue · method · L51-L55 — [Test]
- IsSecretLike_OrdinaryVariable_ReturnsFalse · method · L57-L62 — [Test]
