using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class BanditSimulationTests
{
    private static readonly double[] Chances = [0.2, 0.5, 0.7];

    [Fact]
    public void EveryStrategyIsReportedInOrder() => Assert.Equal(BanditSimulation.Strategies, BanditSimulation.Play(Chances, 100, 0.1, 1).Select(o => o.Strategy));

    [Fact]
    public void PullsAddUpToTheRoundsAndRewardNeverExceedsThem()
    {
        foreach (var outcome in BanditSimulation.Play(Chances, 500, 0.1, 2))
        {
            Assert.Equal(500, outcome.Pulls.Sum());
            Assert.InRange(outcome.Reward, 0, 500);
            Assert.True(outcome.Regret >= 0);
        }
    }

    [Fact]
    public void LearningStrategiesBeatRandomPulling()
    {
        var outcomes = BanditSimulation.Play(Chances, 5000, 0.1, 1).ToDictionary(o => o.Strategy);

        Assert.All(new[] { "epsilon-greedy", "ucb1", "thompson" }, name => Assert.True(outcomes[name].Regret < outcomes["random"].Regret / 5));
        Assert.True(outcomes["thompson"].Regret < outcomes["epsilon-greedy"].Regret);
        Assert.Equal(2, outcomes["thompson"].Pulls.ToList().IndexOf(outcomes["thompson"].Pulls.Max()));
    }

    [Fact]
    public void RandomPullingSpreadsPullsEvenly()
    {
        var random = BanditSimulation.Play(Chances, 3000, 0.1, 3)[0];

        Assert.All(random.Pulls, count => Assert.InRange(count, 850, 1150));
        Assert.Equal(3000 * 0.7 - (random.Pulls[0] * 0.2 + random.Pulls[1] * 0.5 + random.Pulls[2] * 0.7), random.Regret, 6);
    }

    [Fact]
    public void FullyGreedyIsStillValidAndPullsEveryArmOnce()
    {
        var greedy = BanditSimulation.Play(Chances, 50, 0, 4)[1];

        Assert.All(greedy.Pulls, count => Assert.True(count >= 1));
    }

    [Fact]
    public void ACertainArmWinsEveryTime()
    {
        var outcomes = BanditSimulation.Play([0, 1], 200, 0.1, 5);

        Assert.All(outcomes.Skip(1), outcome => Assert.True(outcome.Reward > 150));
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutcomes() =>
        Assert.Equal(BanditSimulation.Play(Chances, 300, 0.1, 6).Select(o => o.Reward), BanditSimulation.Play(Chances, 300, 0.1, 6).Select(o => o.Reward));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => BanditSimulation.Play([0.5], 10, 0.1, 1));
        Assert.Throws<ArgumentException>(() => BanditSimulation.Play([0.5, 1.5], 10, 0.1, 1));
        Assert.Throws<ArgumentException>(() => BanditSimulation.Play(new double[21], 10, 0.1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BanditSimulation.Play(Chances, 0, 0.1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BanditSimulation.Play(Chances, 100_001, 0.1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BanditSimulation.Play(Chances, 10, 1.1, 1));
    }
}
