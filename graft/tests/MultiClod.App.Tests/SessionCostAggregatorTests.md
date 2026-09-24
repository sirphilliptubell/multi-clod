# tests/MultiClod.App.Tests/SessionCostAggregatorTests.cs

- SessionCostAggregatorTests · class · L9-L145 — public sealed class SessionCostAggregatorTests
- FormatBadge_NoData_ReturnsNull · method · L11-L15 — [Test]
- FormatBadge_AllKnown_ReturnsPlainDollarAmount · method · L17-L23 — [Test]
- FormatBadge_HasUnknownContribution_PrefixesGreaterThan · method · L25-L31 — [Test]
- FormatBadge_TinyKnownAmount_FloorsToLessThanOneCent · method · L33-L39 — [Test]
- FormatBadge_TinyUnknownAmount_DoesNotDoubleUpFloorAndPrefix · method · L41-L49 — [Test]
- FormatBadge_ExactlyZeroKnownAmount_ShowsPlainZero · method · L51-L57 — [Test]
- Aggregate_SumsKnownCostsAcrossFiles_AndFlagsAnyUnknown · method · L59-L70 — [Test]
- Aggregate_NoUnknownEntries_HasUnknownContributionIsFalse · method · L72-L80 — [Test]
- Aggregate_Breakdown_SortsKnownDescendingWithUnknownLast · method · L82-L96 — [Test]
- Aggregate_Breakdown_SumsSameModelAcrossFiles · method · L98-L108 — [Test]
- Aggregate_Breakdown_StickyNullAcrossFiles · method · L110-L120 — [Test]
- FormatBreakdown_NoData_ReturnsNull · method · L122-L126 — [Test]
- FormatBreakdown_FormatsOneLinePerModel_InBreakdownOrder · method · L128-L144 — [Test]
