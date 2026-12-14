using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class QueueSimulationTests
{
    [Fact]
    public void TheoryForOneServerIsRhoOverMuMinusLambda() => Assert.Equal(4, QueueSimulation.TheoreticalWait(0.8, 1, 1)!.Value, 9);

    [Fact]
    public void TheoryForTwoServersMatchesErlangC() => Assert.Equal(1.7778, QueueSimulation.TheoreticalWait(1.6, 1, 2)!.Value, 3);

    [Fact]
    public void ExtraServersCutTheWait() => Assert.True(QueueSimulation.TheoreticalWait(0.9, 1, 2) < QueueSimulation.TheoreticalWait(0.9, 1, 1));

    [Fact]
    public void AnOverloadedQueueHasNoFiniteTheory()
    {
        Assert.Null(QueueSimulation.TheoreticalWait(1, 1, 1));
        Assert.Null(QueueSimulation.TheoreticalWait(3, 1, 2));
    }

    [Fact]
    public void TheSimulatedWaitMatchesTheory()
    {
        var report = QueueSimulation.Run(0.8, 1, 1, 100_000, new Random(1));

        Assert.InRange(report.MeanWait, 3.5, 4.5);
        Assert.InRange(report.Utilisation, 0.77, 0.83);
        Assert.Equal(report.MeanWait + 1, report.MeanTimeInSystem, 0.1);
    }

    [Fact]
    public void ManyServersMeanLittleWaiting()
    {
        var report = QueueSimulation.Run(1, 1, 20, 5000, new Random(2));

        Assert.True(report.MeanWait < 0.01);
        Assert.Equal(0, report.LongestQueue);
    }

    [Fact]
    public void AnOverloadedQueueGrowsOverTime()
    {
        var report = QueueSimulation.Run(3, 1, 1, 3000, new Random(3));

        Assert.Equal(QueueSimulation.Samples, report.QueueLengths.Count);
        Assert.True(report.QueueLengths[^1] > report.QueueLengths[0]);
        Assert.True(report.Utilisation > 0.99);
    }

    [Fact]
    public void TheSameSeedGivesTheSameReport()
    {
        var first = QueueSimulation.Run(1, 2, 1, 500, new Random(4));
        var second = QueueSimulation.Run(1, 2, 1, 500, new Random(4));

        Assert.Equal(first.MeanWait, second.MeanWait);
        Assert.Equal(first.QueueLengths, second.QueueLengths);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.Run(0, 1, 1, 100, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.Run(1, 0, 1, 100, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.Run(1, 1, 0, 100, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.Run(1, 1, 51, 100, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.Run(1, 1, 1, 9, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.TheoreticalWait(1, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => QueueSimulation.TheoreticalWait(0, 1, 1));
    }
}
