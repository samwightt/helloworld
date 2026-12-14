using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingRoundOrdersTests
{
    [Fact]
    public void Names_AreListedInOrder() =>
        Assert.Equal(["same", "rotate", "alternate"], GreetingRoundOrders.Names);

    [Theory]
    [InlineData("same", RoundOrder.Same)]
    [InlineData("Rotate", RoundOrder.Rotate)]
    [InlineData("ALTERNATE", RoundOrder.Alternate)]
    public void TryFind_IgnoresCase(string name, RoundOrder expected)
    {
        Assert.True(GreetingRoundOrders.TryFind(name, out var order));
        Assert.Equal(expected, order);
    }

    [Fact]
    public void TryFind_WithAnUnknownName_ReturnsFalse() =>
        Assert.False(GreetingRoundOrders.TryFind("zigzag", out _));
}
