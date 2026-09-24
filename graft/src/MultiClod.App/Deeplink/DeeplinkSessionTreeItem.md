# src/MultiClod.App/Deeplink/DeeplinkSessionTreeItem.cs

- DeeplinkSessionTreeItem · class · L9-L13 — internal sealed record DeeplinkSessionTreeItem(string DisplayName, string FilePath, IReadOnlyList<DeeplinkSessionTreeItem> Children)
- Leaf · method · L11-L12 — public static DeeplinkSessionTreeItem Leaf(string displayName, string filePath) =>
- DeeplinkOtherFileItem · class · L16-L16 — internal sealed record DeeplinkOtherFileItem(string DisplayName, string FilePath);
