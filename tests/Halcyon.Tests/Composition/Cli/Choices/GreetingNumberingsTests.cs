using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingNumberingsTests
{
    [Theory]
    [InlineData("none", LineNumbering.None)]
    [InlineData("dot", LineNumbering.Dot)]
    [InlineData("PAREN", LineNumbering.Paren)]
    [InlineData("bracket", LineNumbering.Bracket)]
    [InlineData("Roman", LineNumbering.Roman)]
    [InlineData("LETTER", LineNumbering.Letter)]
    public void TryFind_FindsANumberingInAnyCase(string name, LineNumbering expected)
    {
        Assert.True(GreetingNumberings.TryFind(name, out var found));
        Assert.Equal(expected, found);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingNumberings.TryFind("hex", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["none", "dot", "paren", "bracket", "roman", "letter", "hash", "colon", "upper-roman", "upper-letter", "padded", "dash", "slash", "arrow", "pipe", "star", "plus", "equals", "tilde", "caret", "percent", "at", "dollar", "bang"], GreetingNumberings.Names);
}
