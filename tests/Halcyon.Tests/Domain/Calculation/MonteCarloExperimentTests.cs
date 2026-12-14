using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class MonteCarloExperimentTests
{
    private static double Final(MonteCarloExperiment experiment, int trials, int seed) => experiment.Run(trials, new Random(seed))[^1].Estimate;

    [Fact]
    public void PiIsEstimatedNearlyRight() => Assert.InRange(Final(MonteCarloExperiment.Pi(), 200_000, 1), 3.1, 3.19);

    [Fact]
    public void BuffonsNeedleEstimatesPiToo() => Assert.InRange(Final(MonteCarloExperiment.Buffon(), 200_000, 2), 3.05, 3.25);

    [Fact]
    public void TheBirthdayParadoxPutsTwentyThreePeopleAtJustOverHalf()
    {
        var experiment = MonteCarloExperiment.Birthday(23);
        Assert.Equal(0.5073, experiment.Exact, 3);
        Assert.InRange(Final(experiment, 100_000, 3), 0.49, 0.53);
    }

    [Fact]
    public void SwitchingWinsTwoThirdsOfMontyHallGames()
    {
        var experiment = MonteCarloExperiment.Monty();
        Assert.Equal(2.0 / 3, experiment.Exact, 10);
        Assert.InRange(Final(experiment, 50_000, 4), 0.65, 0.69);
    }

    [Fact]
    public void TheCouponCollectorNeedsAboutTwentyNineDrawsForTen()
    {
        var experiment = MonteCarloExperiment.Coupon(10);
        Assert.Equal(29.2897, experiment.Exact, 3);
        Assert.InRange(Final(experiment, 20_000, 5), 28.5, 30.0);
    }

    [Fact]
    public void OneCouponNeedsExactlyOneDraw() => Assert.Equal(1, Final(MonteCarloExperiment.Coupon(1), 50, 6));

    [Fact]
    public void CheckpointsAreAtPowersOfTenAndTheEnd() =>
        Assert.Equal([1, 10, 100, 250], MonteCarloExperiment.Pi().Run(250, new Random(1)).Select(point => point.Trials));

    [Fact]
    public void ARunThatEndsOnAPowerOfTenHasNoDuplicate() =>
        Assert.Equal([1, 10, 100], MonteCarloExperiment.Pi().Run(100, new Random(1)).Select(point => point.Trials));

    [Fact]
    public void TheSameSeedGivesTheSameRun() =>
        Assert.Equal(MonteCarloExperiment.Monty().Run(500, new Random(8)), MonteCarloExperiment.Monty().Run(500, new Random(8)));

    [Fact]
    public void MoreTrialsGetCloserOnAverage()
    {
        var experiment = MonteCarloExperiment.Pi();
        var run = experiment.Run(100_000, new Random(9));
        Assert.True(Math.Abs(run[^1].Estimate - Math.PI) < Math.Abs(run[0].Estimate - Math.PI));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(366)]
    public void BirthdayGroupsAreBounded(int people) => Assert.Throws<ArgumentOutOfRangeException>(() => MonteCarloExperiment.Birthday(people));

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public void CouponSetsAreBounded(int coupons) => Assert.Throws<ArgumentOutOfRangeException>(() => MonteCarloExperiment.Coupon(coupons));

    [Theory]
    [InlineData(0)]
    [InlineData(10_000_001)]
    public void TrialCountsAreBounded(int trials) => Assert.Throws<ArgumentOutOfRangeException>(() => MonteCarloExperiment.Pi().Run(trials, new Random(1)));
}
