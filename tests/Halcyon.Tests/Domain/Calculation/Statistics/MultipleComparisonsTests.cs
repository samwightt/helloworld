using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class MultipleComparisonsTests
{
    private static readonly double[] Sample = [0.01, 0.04, 0.03, 0.005];

    private static double[] Adjusted(CorrectionMethod method) => [.. MultipleComparisons.Adjust(Sample, method).Select(a => a.Adjusted)];

    [Fact]
    public void BonferroniMultipliesByTheCount() =>
        Assert.Equal([0.04, 0.16, 0.12, 0.02], Adjusted(CorrectionMethod.Bonferroni).Select(x => Math.Round(x, 9)));

    [Fact]
    public void HolmStepsDownAndStaysMonotone() =>
        // sorted: 0.005*4=0.02, 0.01*3=0.03, 0.03*2=0.06, 0.04*1=0.04 -> max(0.06) = 0.06
        Assert.Equal([0.03, 0.06, 0.06, 0.02], Adjusted(CorrectionMethod.Holm).Select(x => Math.Round(x, 9)));

    [Fact]
    public void BenjaminiHochbergMatchesTheReferenceExample() =>
        // sorted p*m/rank: 0.02, 0.02, 0.04, 0.04 (already monotone)
        Assert.Equal([0.02, 0.04, 0.04, 0.02], Adjusted(CorrectionMethod.BenjaminiHochberg).Select(x => Math.Round(x, 9)));

    [Fact]
    public void MethodsAreOrderedByPower()
    {
        for (var i = 0; i < Sample.Length; i++)
        {
            Assert.True(Adjusted(CorrectionMethod.BenjaminiHochberg)[i] <= Adjusted(CorrectionMethod.Holm)[i] + 1e-12);
            Assert.True(Adjusted(CorrectionMethod.Holm)[i] <= Adjusted(CorrectionMethod.Bonferroni)[i] + 1e-12);
            Assert.True(Adjusted(CorrectionMethod.BenjaminiHochberg)[i] >= Sample[i]);
        }
    }

    [Fact]
    public void AdjustedValuesAreCappedAtOne() =>
        Assert.All(MultipleComparisons.Adjust([0.9, 0.8, 0.7], CorrectionMethod.Bonferroni), a => Assert.True(a.Adjusted <= 1));

    [Fact]
    public void ASingleTestIsUnchanged() => Assert.Equal(0.03, MultipleComparisons.Adjust([0.03], CorrectionMethod.Holm)[0].Adjusted);

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => MultipleComparisons.Adjust([], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => MultipleComparisons.Adjust([0.5, 1.5], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => MultipleComparisons.Adjust([-0.1], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => MultipleComparisons.Adjust([double.NaN], CorrectionMethod.Holm));
    }
}
