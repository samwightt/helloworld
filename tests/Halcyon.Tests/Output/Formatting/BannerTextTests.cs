using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class BannerTextTests
{
    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("", "")]
    [InlineData("{count}", "3")]
    [InlineData("{rounds}", "2")]
    [InlineData("{total}", "6")]
    [InlineData("{count} of {total} in {rounds}", "3 of 6 in 2")]
    [InlineData("{{count}}", "{count}")]
    [InlineData("a {{ b }} c", "a { b } c")]
    public void TryFill_ReplacesPlaceholdersAndUnescapesBraces(string text, string expected)
    {
        Assert.True(BannerText.TryFill(text, 3, 2, out var filled, out var problem));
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
        Assert.False(BannerText.TryFill(text, 3, 2, out _, out var problem));
        Assert.NotNull(problem);
    }

    [Fact]
    public void TryFill_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => BannerText.TryFill(null!, 1, 1, out _, out _));

    [Fact]
    public void Placeholders_AreListedInOrder() =>
        Assert.Equal(["{count}", "{rounds}", "{total}"], BannerText.Placeholders);
}
