using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class AliquotSequenceTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(6, 6)]
    [InlineData(12, 16)]
    [InlineData(220, 284)]
    [InlineData(284, 220)]
    [InlineData(1_000_000_007, 1)]
    public void ProperDivisorSums(long number, long expected) => Assert.Equal(expected, AliquotSequence.ProperDivisorSum(number));

    [Theory]
    [InlineData(6, (int)AliquotEnding.Perfect, 1)]
    [InlineData(28, (int)AliquotEnding.Perfect, 1)]
    [InlineData(220, (int)AliquotEnding.Amicable, 2)]
    [InlineData(12496, (int)AliquotEnding.Sociable, 5)]
    [InlineData(95, (int)AliquotEnding.JoinsCycle, 1)]
    [InlineData(12, (int)AliquotEnding.Terminates, 0)]
    [InlineData(1, (int)AliquotEnding.Terminates, 0)]
    public void TheEndingIsClassified(long start, int ending, int period)
    {
        var trace = AliquotSequence.Trace(start, 100);
        Assert.Equal((AliquotEnding)ending, trace.Ending);
        Assert.Equal(period, trace.Period);
    }

    [Fact]
    public void ATerminatingSequenceListsEveryTerm() => Assert.Equal([12, 16, 15, 9, 4, 3, 1, 0], AliquotSequence.Trace(12, 100).Terms);

    [Fact]
    public void TheStepLimitStopsAnOpenSequence()
    {
        var (terms, ending, _) = AliquotSequence.Trace(276, 5);
        Assert.Equal(AliquotEnding.Unfinished, ending);
        Assert.Equal(6, terms.Count);
    }

    [Fact]
    public void AGrowingSequenceCanEscapeTheLimit() => Assert.Equal(AliquotEnding.Escapes, AliquotSequence.Trace(AliquotSequence.Limit, 5).Ending);

    [Theory]
    [InlineData(0)]
    [InlineData(1_000_000_000_001)]
    public void OutOfRangeNumbersAreRefused(long number) => Assert.Throws<ArgumentOutOfRangeException>(() => AliquotSequence.ProperDivisorSum(number));

    [Fact]
    public void ZeroStepsAreRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => AliquotSequence.Trace(6, 0));
}
