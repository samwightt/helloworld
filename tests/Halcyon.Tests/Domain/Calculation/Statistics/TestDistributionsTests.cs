using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class TestDistributionsTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(5, 3.1780538303479458)]
    [InlineData(0.5, 0.5723649429247001)]
    public void LogGammaMatchesKnownValues(double x, double expected) => Assert.InRange(TestDistributions.LogGamma(x), expected - 1e-8, expected + 1e-8);

    [Fact]
    public void TheBetaFunctionOfUniformShapesIsTheIdentity() => Assert.InRange(TestDistributions.RegularizedBeta(1, 1, 0.3), 0.3 - 1e-12, 0.3 + 1e-12);

    [Fact]
    public void TheBetaFunctionHasFixedEnds()
    {
        Assert.Equal(0, TestDistributions.RegularizedBeta(2, 3, 0));
        Assert.Equal(1, TestDistributions.RegularizedBeta(2, 3, 1));
    }

    [Fact]
    public void TheBetaFunctionIsSymmetric() =>
        Assert.InRange(TestDistributions.RegularizedBeta(2, 5, 0.3) + TestDistributions.RegularizedBeta(5, 2, 0.7), 1 - 1e-12, 1 + 1e-12);

    [Fact]
    public void TheStudentPValueMatchesTables()
    {
        Assert.InRange(TestDistributions.StudentTwoSided(2.228, 10), 0.0499, 0.0501);
        Assert.InRange(TestDistributions.StudentTwoSided(0, 7), 0.9999999, 1.0000001);
    }

    [Fact]
    public void TheFPValueMatchesTables() => Assert.InRange(TestDistributions.FUpperTail(4.103, 2, 10), 0.0499, 0.0501);

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestDistributions.RegularizedBeta(0, 1, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestDistributions.RegularizedBeta(1, 1, 1.5));
    }
}
