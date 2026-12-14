using Halcyon.Domain.Dice;

namespace Halcyon.Tests.Domain.Dice;

public class DiceDistributionTests
{
    private static DiceDistribution Of(string expression) => DiceExpression.Parse(expression).Distribution();

    [Fact]
    public void TwoSixSidedDiceFollowTheFamiliarTriangle()
    {
        var distribution = Of("2d6");

        Assert.True(distribution.Exact);
        Assert.Equal(11, distribution.Chances.Count);
        Assert.Equal(1.0 / 36, distribution.Chances[2], 12);
        Assert.Equal(6.0 / 36, distribution.Chances[7], 12);
        Assert.Equal(7, distribution.Mean, 12);
    }

    [Fact]
    public void ConstantsShiftTheTotals()
    {
        var distribution = Of("d4+10");

        Assert.Equal([11, 12, 13, 14], distribution.Chances.Keys);
        Assert.All(distribution.Chances.Values, chance => Assert.Equal(0.25, chance, 12));
    }

    [Fact]
    public void SubtractedDiceMirrorTheTotals()
    {
        var distribution = Of("5-d4");

        Assert.Equal([1, 2, 3, 4], distribution.Chances.Keys);
    }

    [Fact]
    public void KeepingTheBestDiceIsExactForSmallPools()
    {
        var distribution = Of("4d6k3");

        Assert.True(distribution.Exact);
        Assert.Equal(1.0 / 1296, distribution.Chances[3], 12);
        Assert.Equal(12.2446, distribution.Mean, 3);
    }

    [Fact]
    public void AdvantageBeatsASingleRoll()
    {
        Assert.Equal(13.825, Of("2d20k1").Mean, 3);
        Assert.Equal(7.175, Of("2d20kl1").Mean, 3);
    }

    [Fact]
    public void ProbabilitiesSumToOne() =>
        Assert.Equal(1.0, Of("3d8+2d4-1").Chances.Values.Sum(), 9);

    [Fact]
    public void LargeKeepPoolsAreEstimatedRepeatably()
    {
        var first = Of("10d20k3");

        Assert.False(first.Exact);
        Assert.Equal(first.Mean, Of("10d20k3").Mean);
        Assert.Equal(1.0, first.Chances.Values.Sum(), 9);
    }
}
