using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class KaplanMeierTests
{
    [Fact]
    public void WithoutCensoringItIsTheShrinkingFractionAlive()
    {
        var steps = KaplanMeier.Estimate(KaplanMeier.Parse("1\n2\n3\n4"));

        Assert.Equal([0.75, 0.5, 0.25, 0.0], steps.Select(s => s.Survival));
        Assert.Equal([4, 3, 2, 1], steps.Select(s => s.AtRisk));
    }

    [Fact]
    public void CensoredSubjectsLeaveTheRiskSetWithoutAStep()
    {
        var steps = KaplanMeier.Estimate(KaplanMeier.Parse("1 1\n2 0\n3 1\n4 1"));

        Assert.Equal([1.0, 3, 4], steps.Select(s => s.Time));
        Assert.Equal(0.75, steps[0].Survival, 9);
        Assert.Equal(0.75 * 0.5, steps[1].Survival, 9);
        Assert.Equal(2, steps[1].AtRisk);
    }

    [Fact]
    public void TiedEventsShareAStep()
    {
        var steps = KaplanMeier.Estimate(KaplanMeier.Parse("2\n2\n5\n6"));

        Assert.Equal(2, steps[0].Events);
        Assert.Equal(0.5, steps[0].Survival, 9);
    }

    [Fact]
    public void TheMedianIsTheFirstTimeAtOrBelowHalf()
    {
        var steps = KaplanMeier.Estimate(KaplanMeier.Parse("1\n2\n3\n4"));

        Assert.Equal(2, KaplanMeier.Median(steps));
        Assert.Null(KaplanMeier.Median(KaplanMeier.Estimate(KaplanMeier.Parse("1\n5 0\n6 0\n7 0"))));
    }

    [Fact]
    public void TheIntervalBracketsTheEstimate()
    {
        var step = KaplanMeier.Estimate(KaplanMeier.Parse("1\n2\n3\n4\n5\n6\n7\n8\n9\n10"))[4];

        Assert.True(step.Low < step.Survival && step.Survival < step.High);
        Assert.InRange(step.Low, 0, 1);
        Assert.InRange(step.High, 0, 1);
    }

    [Fact]
    public void ParsingIgnoresCommentsBlankLinesAndCommas()
    {
        var parsed = KaplanMeier.Parse("# study\n\n3, 1\n5 0\n");

        Assert.Equal([(3.0, true), (5.0, false)], parsed);
    }

    [Theory]
    [InlineData("x")]
    [InlineData("1 2")]
    [InlineData("-1")]
    [InlineData("1 1 1")]
    public void BadLinesAreRefused(string text) => Assert.Throws<FormatException>(() => KaplanMeier.Parse(text));

    [Fact]
    public void NoObservationsAreRefused() => Assert.Throws<ArgumentException>(() => KaplanMeier.Parse("# nothing"));
}
