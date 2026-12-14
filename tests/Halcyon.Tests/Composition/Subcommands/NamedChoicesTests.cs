using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class NamedChoicesTests
{
    private static readonly NamedChoices<int> Sizes = new("size", ("small", 1), ("large", 2));

    private static SubcommandArguments Parse(params string[] args)
    {
        Assert.True(SubcommandArguments.TryParse(args, ["--size"], [], out var parsed, out _));
        return parsed;
    }

    [Fact]
    public void ItListsTheNamesForUsageLines() => Assert.Equal("small|large", Sizes.Usage);

    [Fact]
    public void AnAbsentOptionGivesTheFallback()
    {
        Assert.True(Sizes.TryResolve(Parse(), "--size", 7, out var value, out var problem));
        Assert.Equal(7, value);
        Assert.Null(problem);
    }

    [Theory]
    [InlineData("small", 1)]
    [InlineData("LARGE", 2)]
    public void ANameResolvesCaseInsensitively(string name, int expected)
    {
        Assert.True(Sizes.TryResolve(Parse("--size", name), "--size", 7, out var value, out _));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void AnUnknownNameExplainsTheChoices()
    {
        Assert.False(Sizes.TryResolve(Parse("--size", "huge"), "--size", 7, out var value, out var problem));
        Assert.Equal(7, value);
        Assert.Equal("Unknown size 'huge'. Choose one of: small, large.", problem);
    }

    [Fact]
    public void ChoicesCanBeTheNamesThemselves()
    {
        var styles = NamedChoices.Of("style", "bars", "spark");

        Assert.True(styles.TryResolve(Parse("--size", "Spark"), "--size", "bars", out var value, out _));
        Assert.Equal("spark", value);
    }

    [Fact]
    public void TryResolveName_ResolvesADirectNameIgnoringCase()
    {
        Assert.True(Sizes.TryResolveName(Sizes.Usage.Split('|')[0].ToUpperInvariant(), out _, out var problem));
        Assert.Null(problem);
        Assert.False(Sizes.TryResolveName("huge", out _, out problem));
        Assert.Contains("Unknown", problem);
    }
}
