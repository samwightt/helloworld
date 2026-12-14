using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class TTestPowerTests
{
    [Theory]
    [InlineData(0.5, 64)]
    [InlineData(0.8, 26)]
    [InlineData(0.2, 394)]
    public void TwoSamplePlansMatchPublishedTables(double effect, int expected) =>
        Assert.InRange(TTestPower.Plan(effect, 0.05, 0.8, true).PerGroup, expected - 1, expected + 1);

    [Fact]
    public void OneSamplePlansMatchPublishedTables() =>
        Assert.InRange(TTestPower.Plan(0.5, 0.05, 0.8, false).PerGroup, 33, 35);

    [Fact]
    public void PowerRisesWithSampleSizeAndEffect()
    {
        Assert.True(TTestPower.Power(50, 0.5, 0.05, true) > TTestPower.Power(20, 0.5, 0.05, true));
        Assert.True(TTestPower.Power(30, 0.8, 0.05, true) > TTestPower.Power(30, 0.3, 0.05, true));
    }

    [Fact]
    public void WithNoEffectPowerApproachesAlphaLimit() => Assert.InRange(TTestPower.Power(30, 0.001, 0.05, true), 0.04, 0.06);

    [Fact]
    public void ThePlanReachesItsTargetAndOneFewerDoesNot()
    {
        var plan = TTestPower.Plan(0.4, 0.05, 0.9, true);

        Assert.True(plan.Power >= 0.9);
        Assert.True(TTestPower.Power(plan.PerGroup - 1, 0.4, 0.05, true) < 0.9);
    }

    [Fact]
    public void ASignOnTheEffectIsIgnored() => Assert.Equal(TTestPower.Power(40, 0.5, 0.05, true), TTestPower.Power(40, -0.5, 0.05, true));

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => TTestPower.Power(1, 0.5, 0.05, true));
        Assert.Throws<ArgumentException>(() => TTestPower.Power(10, 0, 0.05, true));
        Assert.Throws<ArgumentException>(() => TTestPower.Power(10, 0.5, 1, true));
        Assert.Throws<ArgumentException>(() => TTestPower.Plan(0.5, 0.05, 0.04, true));
        Assert.Throws<ArgumentException>(() => TTestPower.Plan(1e-6, 0.05, 0.8, true));
    }
}
