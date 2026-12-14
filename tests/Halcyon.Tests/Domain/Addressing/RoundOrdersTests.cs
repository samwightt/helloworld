using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class RoundOrdersTests
{
    private static readonly string[] Names = ["A", "B", "C"];

    [Theory]
    [InlineData(RoundOrder.Same, 0, "ABC")]
    [InlineData(RoundOrder.Same, 5, "ABC")]
    [InlineData(RoundOrder.Rotate, 0, "ABC")]
    [InlineData(RoundOrder.Rotate, 1, "BCA")]
    [InlineData(RoundOrder.Rotate, 2, "CAB")]
    [InlineData(RoundOrder.Rotate, 3, "ABC")]
    [InlineData(RoundOrder.Alternate, 0, "ABC")]
    [InlineData(RoundOrder.Alternate, 1, "CBA")]
    [InlineData(RoundOrder.Alternate, 2, "ABC")]
    public void Apply_PutsEachRoundInItsOrder(RoundOrder order, int round, string expected) =>
        Assert.Equal(expected, string.Concat(RoundOrders.Apply(order, Names, round)));

    [Fact]
    public void Apply_WithNoItems_LeavesThemAlone() =>
        Assert.Empty(RoundOrders.Apply(RoundOrder.Rotate, Array.Empty<string>(), 3));

    [Fact]
    public void Apply_WithANegativeRound_Throws() =>
        Assert.Equal("round", Assert.Throws<ArgumentOutOfRangeException>(() => RoundOrders.Apply(RoundOrder.Same, Names, -1)).ParamName);

    [Fact]
    public void Apply_WithAnUnknownOrder_Throws() =>
        Assert.Equal("order", Assert.Throws<ArgumentOutOfRangeException>(() => RoundOrders.Apply((RoundOrder)99, Names, 0)).ParamName);

    [Fact]
    public void Apply_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => RoundOrders.Apply<string>(RoundOrder.Same, null!, 0));
}
