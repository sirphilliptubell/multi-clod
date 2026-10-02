# src/MultiClod.App/Deeplink/StartBatchProjectPicker.cs

- StartBatchProjectChoice · class · L8-L13 — internal sealed record StartBatchProjectChoice(string? ExistingProjectName, string? NewProjectName)
- Existing · method · L10-L10 — public static StartBatchProjectChoice Existing(string name) => new(name, null);
- New · method · L12-L12 — public static StartBatchProjectChoice New(string name) => new(null, name);
- ProjectPickerState · class · L16-L16 — internal sealed record ProjectPickerState(string? SelectedExisting, bool IsNewProject, string NewProjectName);
- StartBatchProjectPicker · class · L23-L60 — internal static class StartBatchProjectPicker
- BuildEntries · method · L30-L39 — public static IReadOnlyList<string> BuildEntries(IEnumerable<string> existingProjectNames)
- Initial · method · L44-L56 — public static ProjectPickerState Initial(IReadOnlyList<string> entries, string? requestedProject, string? selectedProjectName)
- Find · method · L58-L59 — private static string? Find(IReadOnlyList<string> entries, string name) =>
