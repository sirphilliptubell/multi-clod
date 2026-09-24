# tests/MultiClod.App.Tests/DeleteTreeEditTests.cs

- DeleteTreeEditTests · class · L6-L178 — public sealed class DeleteTreeEditTests
- TryApply_RunsHooksAndRemovesNode · method · L8-L37 — [Test]
- TryApply_NodeStillHasChildren_ReturnsNullAndSurfacesError · method · L39-L65 — [Test]
- Undo_RestoresNodeAtOriginalIndex · method · L67-L96 — [Test]
- Undo_RestoringLastChildOutOfUncategorized_ResurrectsUncategorized · method · L98-L127 — [Test]
- Redo_RunsHooksAndDeletesAgain · method · L129-L159 — [Test]
- CreateScratchDirectory · method · L161-L166 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L168-L177 — private static void DeleteScratchDirectory(string path)
