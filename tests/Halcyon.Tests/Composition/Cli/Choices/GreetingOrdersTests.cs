using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingOrdersTests
{
    private static readonly string[] Typed = ["grace", "Ada", "Zed", "ada"];

    [Theory]
    [InlineData("given", new[] { "grace", "Ada", "Zed", "ada" })]
    [InlineData("ascending", new[] { "Ada", "ada", "grace", "Zed" })]
    [InlineData("reversed", new[] { "ada", "Zed", "Ada", "grace" })]
    [InlineData("DESCENDING", new[] { "Zed", "grace", "Ada", "ada" })]
    public void TryFind_ReturnsAFunctionThatOrdersNames(string name, string[] expected)
    {
        Assert.True(GreetingOrders.TryFind(name, out var arrange));
        Assert.Equal(expected, arrange(Typed));
    }

    [Theory]
    [InlineData("shortest", new[] { "Al", "Bo", "Cyd", "Dionne" })]
    [InlineData("longest", new[] { "Dionne", "Cyd", "Al", "Bo" })]
    public void TryFind_OrdersByLengthKeepingTheTypedOrderOfTies(string name, string[] expected)
    {
        Assert.True(GreetingOrders.TryFind(name, out var arrange));
        Assert.Equal(expected, arrange(["Dionne", "Al", "Cyd", "Bo"]));
    }

    [Fact]
    public void TryFind_SurnameOrdersByTheLastWordKeepingTheTypedOrderOfTies()
    {
        Assert.True(GreetingOrders.TryFind("surname", out var arrange));
        Assert.Equal(["Grace Hopper", "Bo Lovelace", "Ada Lovelace", "Zed"], arrange(["Bo Lovelace", "Zed", "Ada Lovelace", "Grace Hopper"]));
    }

    [Fact]
    public void TryFind_CountsTextElementsNotCodeUnits()
    {
        Assert.True(GreetingOrders.TryFind("shortest", out var arrange));
        Assert.Equal(["\u4f60\u597d", "Ada"], arrange(["Ada", "\u4f60\u597d"]));
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingOrders.TryFind("random", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["given", "ascending", "descending", "reversed", "shortest", "longest", "surname", "outside-in", "length-alpha", "interleaved", "vowels", "middle-out", "short-long", "rotated", "consonants", "palindromes", "last-letter", "distinct-letters"], GreetingOrders.Names);
}
