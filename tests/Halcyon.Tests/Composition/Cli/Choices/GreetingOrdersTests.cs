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

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingOrders.TryFind("random", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["given", "ascending", "descending", "reversed"], GreetingOrders.Names);
}
