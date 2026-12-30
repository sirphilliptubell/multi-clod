namespace MultiClod.App.Deeplink;

/// <summary>
/// Turns a deeplink source into a stable string used both to key the in-memory window registry
/// (DeeplinkImportWindowRegistry) and to derive the on-disk extraction folder name
/// (DeeplinkImportStorage) - so re-clicking the same link always maps to the same window/folder
/// regardless of incidental casing differences.
/// </summary>
internal static class DeeplinkSourceKey
{
    // Windows paths are case-insensitive, so uppercasing the already-canonical path makes two
    // different-cased references to the same file collapse to the same key. A URL's path isn't.
    public static string Normalize(DeeplinkSource source) =>
        source.Kind == DeeplinkSourceKind.Web ? source.Address : source.Address.ToUpperInvariant();
}
