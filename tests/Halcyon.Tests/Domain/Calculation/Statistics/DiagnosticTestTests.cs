using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class DiagnosticTestTests
{
    private static DiagnosticTest Screening => new(0.01, 0.99, 0.95);

    [Fact]
    public void APositiveResultIsOftenAFalseAlarmForARareCondition() =>
        Assert.Equal(0.99 * 0.01 / ((0.99 * 0.01) + (0.99 * 0.05)), Screening.Update(0.01, true), 9);

    [Fact]
    public void ASecondPositiveRaisesTheChanceFurther()
    {
        var chances = Screening.Sequence([true, true]);

        Assert.InRange(chances[0], 0.166, 0.167);
        Assert.InRange(chances[1], 0.79, 0.81);
    }

    [Fact]
    public void ANegativeResultLowersIt() => Assert.True(Screening.Update(0.01, false) < 0.0002);

    [Fact]
    public void OppositeResultsPartlyCancelOut()
    {
        var test = new DiagnosticTest(0.5, 0.9, 0.9);

        Assert.Equal(0.5, test.Sequence([true, false])[1], 9);
    }

    [Fact]
    public void LikelihoodRatiosMatchTheirDefinitions()
    {
        Assert.Equal(19.8, Screening.PositiveLikelihoodRatio, 9);
        Assert.Equal(0.01 / 0.95, Screening.NegativeLikelihoodRatio, 9);
        Assert.True(double.IsPositiveInfinity(new DiagnosticTest(0.1, 0.9, 1).PositiveLikelihoodRatio));
    }

    [Fact]
    public void NaturalFrequenciesCountThePopulation()
    {
        var (affected, truePositives, unaffected, falsePositives) = Screening.Frequencies(10_000);

        Assert.Equal((100L, 99L, 9900L, 495L), (affected, truePositives, unaffected, falsePositives));
    }

    [Fact]
    public void ACertainPriorStaysCertain() => Assert.Equal(1, new DiagnosticTest(1, 0.8, 0.8).Update(1, true), 9);

    [Fact]
    public void ImpossibleResultsAreRefused() => Assert.Throws<ArgumentException>(() => new DiagnosticTest(0, 0.9, 1).Update(0, true));

    [Theory]
    [InlineData(-0.1, 0.5, 0.5)]
    [InlineData(0.5, 1.1, 0.5)]
    [InlineData(0.5, 0.5, double.NaN)]
    public void BadProbabilitiesAreRefused(double prevalence, double sensitivity, double specificity) =>
        Assert.Throws<ArgumentException>(() => new DiagnosticTest(prevalence, sensitivity, specificity));

    [Fact]
    public void ANonPositivePopulationIsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Screening.Frequencies(0));
}
