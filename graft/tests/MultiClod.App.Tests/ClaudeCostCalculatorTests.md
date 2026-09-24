# tests/MultiClod.App.Tests/ClaudeCostCalculatorTests.cs

- ClaudeCostCalculatorTests · class · L8-L99 — public sealed class ClaudeCostCalculatorTests
- TryGetRate_UnknownSlug_ReturnsNull · method · L10-L16 — [Test]
- TryGetRate_KnownSlug_ReturnsRate · method · L18-L26 — [Test]
- TryGetRate_SonnetFive_BeforeBoundary_ReturnsIntroPricing · method · L28-L38 — [Test]
- TryGetRate_SonnetFive_AtBoundary_ReturnsStandardPricing · method · L40-L50 — [Test]
- HasAnyRateFor_KnownSlug_ReturnsTrue · method · L52-L56 — [Test]
- HasAnyRateFor_UnknownSlug_ReturnsFalse · method · L58-L62 — [Test]
- TryComputeUsd_KnownModel_SumsAllFiveCategories · method · L64-L78 — [Test]
- TryComputeUsd_UnknownModel_ReturnsNull · method · L80-L88 — [Test]
- TryComputeUsd_NoTimestamp_ReturnsNull · method · L90-L98 — [Test]
