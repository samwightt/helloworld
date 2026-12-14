using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class BannerTextTests
{
    private static readonly BannerText.Facts Run = new(3, 2, "Ada", "Linus", ["Ada", "Grace", "Linus"]);

    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("", "")]
    [InlineData("{count}", "3")]
    [InlineData("{rounds}", "2")]
    [InlineData("{total}", "6")]
    [InlineData("{count} of {total} in {rounds}", "3 of 6 in 2")]
    [InlineData("{first}", "Ada")]
    [InlineData("{last}", "Linus")]
    [InlineData("{names}", "Ada, Grace, Linus")]
    [InlineData("{upper}", "ADA, GRACE, LINUS")]
    [InlineData("{sorted}", "Ada, Grace, Linus")]
    [InlineData("{initials}", "AGL")]
    [InlineData("{letters}", "13")]
    [InlineData("{words}", "3")]
    [InlineData("{longest}", "Grace")]
    [InlineData("{shortest}", "Ada")]
    [InlineData("{earliest}", "Ada")]
    [InlineData("{latest}", "Linus")]
    [InlineData("{distinct}", "3")]
    [InlineData("{palindromes}", "1")]
    [InlineData("{middle}", "Grace")]
    [InlineData("{reversed}", "Linus, Grace, Ada")]
    [InlineData("{vowels}", "6")]
    [InlineData("{consonants}", "7")]
    [InlineData("{average}", "4.3")]
    [InlineData("{first} to {last}: {count}", "Ada to Linus: 3")]
    [InlineData("{{count}}", "{count}")]
    [InlineData("a {{ b }} c", "a { b } c")]
    public void TryFill_ReplacesPlaceholdersAndUnescapesBraces(string text, string expected)
    {
        Assert.True(BannerText.TryFill(text, Run, out var filled, out var problem));
        Assert.Equal(expected, filled);
        Assert.Null(problem);
    }

    [Theory]
    [InlineData("{name}")]
    [InlineData("{")]
    [InlineData("{count")]
    [InlineData("}")]
    [InlineData("a } b")]
    public void TryFill_RefusesUnknownPlaceholdersAndLoneBraces(string text)
    {
        Assert.False(BannerText.TryFill(text, Run, out _, out var problem));
        Assert.NotNull(problem);
    }

    [Fact]
    public void TryFill_WithEqualLengthsPicksTheFirst()
    {
        var facts = new BannerText.Facts(2, 1, "Bob", "Cy", ["Bob", "Amy"]);

        Assert.True(BannerText.TryFill("{longest}/{shortest}", facts, out var text, out _));
        Assert.Equal("Bob/Bob", text);
    }

    [Fact]
    public void TryFill_InitialsAreUpperCaseAndEmptyForNobody()
    {
        Assert.True(BannerText.TryFill("{initials}", new BannerText.Facts(2, 1, "ada", "\u00e9ve", ["ada", "\u00e9ve"]), out var text, out _));
        Assert.Equal("A\u00c9", text);
        Assert.True(BannerText.TryFill("[{initials}]", new BannerText.Facts(0, 1, "", "", []), out var empty, out _));
        Assert.Equal("[]", empty);
    }

    [Fact]
    public void TryFill_SortedIgnoresCaseAndTheOrderGreeted()
    {
        var facts = new BannerText.Facts(3, 1, "linus", "Ada", ["linus", "bob", "Ada"]);

        Assert.True(BannerText.TryFill("{sorted}", facts, out var text, out _));
        Assert.Equal("Ada, bob, linus", text);
    }

    [Fact]
    public void TryFill_LettersIsZeroForNobody()
    {
        Assert.True(BannerText.TryFill("{letters}", new BannerText.Facts(0, 1, "", "", []), out var text, out _));
        Assert.Equal("0", text);
    }

    [Fact]
    public void TryFill_WithNobodyGreeted_LeavesLongestAndShortestEmpty()
    {
        var facts = new BannerText.Facts(0, 1, "", "", []);

        Assert.True(BannerText.TryFill("[{longest}{shortest}]", facts, out var text, out _));
        Assert.Equal("[]", text);
    }

    [Fact]
    public void TryFill_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => BannerText.TryFill(null!, Run, out _, out _));

    [Fact]
    public void TryFill_AverageOfNoNames_IsZero()
    {
        Assert.True(BannerText.TryFill("{average}", new BannerText.Facts(0, 1, "", "", []), out var text, out _));
        Assert.Equal("0.0", text);
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "A")]
    [InlineData(2, "A")]
    [InlineData(4, "B")]
    [InlineData(5, "C")]
    public void TryFill_Middle_IsTheMiddleOfTheListOrTheEarlierOfTwo(int count, string expected)
    {
        var names = "ABCDE".Select(letter => letter.ToString()).Take(count).ToArray();

        Assert.True(BannerText.TryFill("{middle}", new BannerText.Facts(count, 1, "", "", names), out var text, out _));
        Assert.Equal(expected, text);
    }

    [Fact]
    public void TryFill_Distinct_IgnoresCaseAndCountsRepeatsOnce()
    {
        Assert.True(BannerText.TryFill("{distinct}", new BannerText.Facts(4, 1, "Ada", "ADA", ["Ada", "Bo", "ada", "ADA"]), out var text, out _));
        Assert.Equal("2", text);
    }

    [Fact]
    public void TryFill_Words_CountsEveryWordOfEveryName()
    {
        Assert.True(BannerText.TryFill("{words}", new BannerText.Facts(2, 1, "Ada Lovelace", "Grace  Brewster Murray Hopper", ["Ada Lovelace", "Grace  Brewster Murray Hopper"]), out var text, out _));
        Assert.Equal("6", text);
    }

    [Fact]
    public void TryFill_Round_IsOnlyForRoundHeaders()
    {
        Assert.True(BannerText.TryFill("Round {round} of {rounds}", Run with { Round = 2 }, out var text, out _));
        Assert.Equal("Round 2 of 2", text);

        Assert.False(BannerText.TryFill("{round}", Run, out _, out var problem));
        Assert.Equal("{round} can only be used in --round-header, --round-footer and --round-divider.", problem);
    }

    [Fact]
    public void TryFill_EarliestAndLatest_IgnoreCaseAndTypedOrder()
    {
        var facts = new BannerText.Facts(3, 1, "zed", "bo", ["zed", "Bo", "amy"]);

        Assert.True(BannerText.TryFill("{earliest}/{latest}", facts, out var text, out _));
        Assert.Equal("amy/zed", text);
    }

    [Fact]
    public void TryFill_EarliestAndLatest_AreEmptyWithNoNames()
    {
        Assert.True(BannerText.TryFill("[{earliest}{latest}]", new BannerText.Facts(0, 1, "", "", []), out var text, out _));
        Assert.Equal("[]", text);
    }

    [Fact]
    public void Placeholders_AreListedInOrder() =>
        Assert.Equal(["{count}", "{rounds}", "{total}", "{first}", "{last}", "{names}", "{upper}", "{sorted}", "{initials}", "{letters}", "{words}", "{longest}", "{shortest}", "{earliest}", "{latest}", "{distinct}", "{palindromes}", "{middle}", "{reversed}", "{vowels}", "{consonants}", "{average}", "{round}"], BannerText.Placeholders);
}
