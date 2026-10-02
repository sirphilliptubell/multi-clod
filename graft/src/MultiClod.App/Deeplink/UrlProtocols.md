# src/MultiClod.App/Deeplink/UrlProtocols.cs

- UrlProtocol · class · L6-L9 — internal readonly record struct UrlProtocol(string Scheme, string DisplayText)
- RegistryKeyPath · variable · L8-L8 — public string RegistryKeyPath => @"Software\Classes\" + this.Scheme;
- UrlProtocols · class · L18-L57 — internal static class UrlProtocols
- All · variable · L23-L27 — public static IReadOnlyList<UrlProtocol> All { get; } =
- IsRegisteredScheme · method · L29-L45 — public static bool IsRegisteredScheme(string? scheme)
- IsLinkArgument · method · L51-L52 — public static bool IsLinkArgument(string argument) =>
- BuildOpenCommand · method · L56-L56 — public static string BuildOpenCommand(string exePath) => $"\"{exePath}\" \"%1\"";
