using System.Text.RegularExpressions;

namespace Assistant.Api.Features.Chat.Services;

public static partial class TtsTextSanitizer
{
    public static string Sanitize(string text)
    {
        var sanitized = MarkdownLinkPattern().Replace(text, "$1");
        sanitized = CodeFencePattern().Replace(sanitized, " ");
        sanitized = HeadingOrQuotePrefixPattern().Replace(sanitized, "");
        sanitized = BulletPrefixPattern().Replace(sanitized, "");
        sanitized = MarkdownFormattingCharsPattern().Replace(sanitized, "");
        sanitized = EmojiPattern().Replace(sanitized, "");

        // Lines are joined into one, so a line that doesn't end in punctuation (a list item, a
        // heading, a paragraph ending in an emoji) gets a period. Without it the voice reads the
        // lines as one run-on sentence, with no pause between them.
        var lines = sanitized
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => SentenceEndPattern().IsMatch(line) ? line : line + ".");

        return SpacesPattern().Replace(string.Join(' ', lines), " ");
    }

    [GeneratedRegex(@"\[([^\]]+)\]\([^)]*\)")]
    private static partial Regex MarkdownLinkPattern();

    [GeneratedRegex("```.*?```", RegexOptions.Singleline)]
    private static partial Regex CodeFencePattern();

    [GeneratedRegex(@"^[ \t]*[>#]+[ \t]*", RegexOptions.Multiline)]
    private static partial Regex HeadingOrQuotePrefixPattern();

    [GeneratedRegex(@"^[ \t]*[-*+][ \t]+", RegexOptions.Multiline)]
    private static partial Regex BulletPrefixPattern();

    [GeneratedRegex(@"[*_~`]")]
    private static partial Regex MarkdownFormattingCharsPattern();

    // BMP symbol blocks that are almost exclusively emoji/pictographs (arrows, misc technical,
    // enclosed alphanumerics, dingbats, supplemental arrows-B, misc symbols and arrows),
    // plus ZWJ, variation selector-16, combining enclosing keycap, and the surrogate-pair
    // emoji blocks that live outside the BMP (U+1F300-U+1FAFF etc).
    [GeneratedRegex(
        "[←-⇿⌀-⏿①-⓿☀-➿⤀-⥿⬀-⯿‍⃣️]" +
        "|\uD83C[\uDC00-\uDFFF]|\uD83D[\uDC00-\uDFFF]|\uD83E[\uDD00-\uDFFF]")]
    private static partial Regex EmojiPattern();

    // Punctuation the voice already pauses on, optionally followed by a closing quote or bracket.
    [GeneratedRegex(@"[.!?…:;,][""'”’)\]]*$")]
    private static partial Regex SentenceEndPattern();

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex SpacesPattern();
}
