# src/MultiClod.App/SessionLog/Rendering/TranscriptJsonFormatting.cs

- TranscriptJsonFormatting · class · L10-L17 — internal static class TranscriptJsonFormatting
- Format · method · L14-L14 — public static string Format(JsonElement element) => JsonSerializer.Serialize(element, IndentedOptions);
- FormatCompact · method · L16-L16 — public static string FormatCompact(JsonElement element) => TextPreview.Truncate(element.GetRawText().Replace('\r', ' ').Replace('\n', ' '));
