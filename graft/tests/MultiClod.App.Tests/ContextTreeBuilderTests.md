# tests/MultiClod.App.Tests/ContextTreeBuilderTests.cs

- ContextTreeBuilderTests · class · L8-L182 — public sealed class ContextTreeBuilderTests
- BuildRoot_ImportToMissingFile_ProducesMissingChild · method · L10-L30 — [Test]
- BuildRoot_AncestorCycle_IsDetectedAndNotExpanded · method · L32-L55 — [Test]
- BuildRoot_DiamondImport_ExpandsIndependentlyInBothBranches · method · L57-L83 — [Test]
- BuildRoot_HopCap_StopsExpandingAtHopFour · method · L85-L114 — [Test]
- BuildRoot_SelfImportAtHopZero_IsImmediatelyACycle · method · L116-L133 — [Test]
- BuildRoot_AncestorComparison_IsCaseInsensitive · method · L135-L156 — [Test]
- WriteFile · method · L158-L163 — private static string WriteFile(string root, string fileName, string content)
- CreateScratchDirectory · method · L165-L170 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L172-L181 — private static void DeleteScratchDirectory(string path)
