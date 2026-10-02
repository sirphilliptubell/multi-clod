# src/MultiClod.Git/Operations/OperationModels.cs

- WorkingTreeStatus · class · L11-L16 — public readonly record struct WorkingTreeStatus(
- WorktreeCheckProgress · class · L22-L22 — public readonly record struct WorktreeCheckProgress(string RelativePath, int Index, int Total);
- GitOperationResult · class · L27-L34 — public sealed record GitOperationResult(bool Success, string Error)
- Ok · variable · L30-L30 — public static GitOperationResult Ok { get; } = new(true, string.Empty);
- Fail · method · L33-L33 — public static GitOperationResult Fail(string error) => new(false, error);
- WorktreeCreateResult · class · L40-L40 — public sealed record WorktreeCreateResult(bool Success, string WorktreePath, string Error);
