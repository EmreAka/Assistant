using Assistant.Api.Features.Chat.Services;

namespace Assistant.Api.Tests.ChatFeatures;

public class TtsTextSanitizerTests
{
    [Fact]
    public void Sanitize_BulletList_EachItemEndsWithAPause()
    {
        const string text = """
                            Bugünkü plan:
                            - Sabah toplantı
                            - Öğlen spor
                            - Akşam yemek
                            """;

        Assert.Equal(
            "Bugünkü plan: Sabah toplantı. Öğlen spor. Akşam yemek.",
            TtsTextSanitizer.Sanitize(text));
    }

    [Fact]
    public void Sanitize_ParagraphsAndHeading_SeparatedBySentences()
    {
        const string text = """
                            ## Özet

                            Toplantı iyi geçti

                            Yarın devam ederiz!
                            """;

        Assert.Equal(
            "Özet. Toplantı iyi geçti. Yarın devam ederiz!",
            TtsTextSanitizer.Sanitize(text));
    }

    [Fact]
    public void Sanitize_LineEndingInEmoji_GetsAPeriodAfterTheEmojiIsRemoved()
    {
        Assert.Equal(
            "Harika iş çıkardın. Kutlamayı hak ettin.",
            TtsTextSanitizer.Sanitize("Harika iş çıkardın 🎉\nKutlamayı hak ettin 🙌"));
    }

    [Theory]
    [InlineData("Ne dersin?\nBence olur.", "Ne dersin? Bence olur.")]
    [InlineData("Şöyle dedi: \"Geliyorum.\"\nSonra gitti.", "Şöyle dedi: \"Geliyorum.\" Sonra gitti.")]
    [InlineData("Peki,\nsonra?", "Peki, sonra?")]
    [InlineData("Belki…\nBilmiyorum.", "Belki… Bilmiyorum.")]
    public void Sanitize_LineAlreadyEndsInPunctuation_NoPeriodAdded(string text, string expected)
    {
        Assert.Equal(expected, TtsTextSanitizer.Sanitize(text));
    }

    [Fact]
    public void Sanitize_LineEndingInBracket_GetsAPeriod()
    {
        Assert.Equal("Görüşürüz (yarın). Tamam.", TtsTextSanitizer.Sanitize("Görüşürüz (yarın)\nTamam."));
    }

    [Fact]
    public void Sanitize_SingleLine_FormattingRemovedAndEndsWithAPeriod()
    {
        Assert.Equal(
            "Bu çok önemli, unutma.",
            TtsTextSanitizer.Sanitize("Bu **çok** önemli, unutma"));
    }

    [Fact]
    public void Sanitize_SingleLineWithPeriod_NotDoubled()
    {
        Assert.Equal("Tamam.", TtsTextSanitizer.Sanitize("Tamam."));
    }

    [Fact]
    public void Sanitize_MarkdownLinkAndCodeFence_RemovedAndLinesStillPaused()
    {
        const string text = """
                            Detaylar [burada](https://example.com)
                            ```
                            var x = 1;
                            ```
                            İyi çalışmalar
                            """;

        Assert.Equal(
            "Detaylar burada. İyi çalışmalar.",
            TtsTextSanitizer.Sanitize(text));
    }

    [Fact]
    public void Sanitize_WindowsLineEndingsAndExtraSpaces_Normalized()
    {
        Assert.Equal(
            "Birinci satır. İkinci satır.",
            TtsTextSanitizer.Sanitize("  Birinci   satır\r\n\r\n  İkinci satır  "));
    }

    [Fact]
    public void Sanitize_OnlyEmoji_ReturnsEmpty()
    {
        Assert.Equal("", TtsTextSanitizer.Sanitize("🎉🙌\n👍"));
    }

    [Fact]
    public void Sanitize_Output_PassesSpeechTagValidationWithTagsAdded()
    {
        var sanitized = TtsTextSanitizer.Sanitize("- Sabah toplantı\n- Akşam yemek");

        Assert.True(TtsSpeechTags.IsValidScript(sanitized, "Sabah toplantı. [pause] Akşam yemek."));
    }
}
