# tests/MultiClod.App.Tests/BatchStartPlanningModelTests.cs

- BatchStartPlanningModelTests · class · L10-L329 — public sealed class BatchStartPlanningModelTests
- RevalidateRow_ExplicitDirectory_WinsOverDefault · method · L12-L29 — [Test]
- RevalidateRow_BlankDirectory_FallsBackToDefault · method · L31-L48 — [Test]
- RevalidateRow_BlankDirectoryAndNoDefault_HasNoResolvedDirectory · method · L50-L60 — [Test]
- RevalidateRow_DirectoryDoesNotExist_IsNotTreatedAsARepo · method · L62-L74 — [Test]
- RevalidateRow_ExistingDirectoryInsideRepo_IsFlaggedAsRepo · method · L76-L95 — [Test]
- CountMissingDirectories_CountsOnlyRowsWithAResolvedButNonExistentDirectory · method · L97-L116 — [Test]
- CountMissingDirectories_ExcludesAWorktreeDestinedRow · method · L118-L139 — [Test]
- RevalidateRow_WorktreesOff_NeverFlagsWillCreateWorktreeEvenInsideARepo · method · L141-L160 — [Test]
- RevalidateRow_BlankFromBranch_ResolvesToPreselectedBranch · method · L162-L182 — [Test]
- RevalidateRow_NonExistentFromBranch_SetsFromBranchError · method · L184-L203 — [Test]
- RevalidateRow_FromBranchErrorOnlyAppliesWhenAWorktreeWouldActuallyBeCreated · method · L205-L223 — [Test]
- RevalidateRow_BlankToBranch_ResolvesToEffectiveFromBranch · method · L225-L243 — [Test]
- RevalidateRow_ToBranchMatchingOnlyARemoteBranch_IsNotTreatedAsExistingLocally · method · L245-L268 — [Test]
- RevalidateRow_ToBranchMatchingALocalBranch_IsTreatedAsExistingLocally · method · L270-L288 — [Test]
- GetInvalidFromBranchErrors_AggregatesAcrossAllRows · method · L290-L310 — [Test]
- CreateScratchDirectory · method · L312-L317 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L319-L328 — private static void DeleteScratchDirectory(string path)
