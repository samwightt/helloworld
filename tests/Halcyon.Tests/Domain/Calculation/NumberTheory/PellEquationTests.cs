using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class PellEquationTests
{
    [Theory]
    [InlineData(2, 3, 2)]
    [InlineData(3, 2, 1)]
    [InlineData(7, 8, 3)]
    [InlineData(61, 1766319049, 226153980)]
    [InlineData(109, 158070671986249, 15140424455100)]
    public void FundamentalSolutionsMatchTheKnownTable(int n, long x, long y) =>
        Assert.Equal(((BigInteger)x, (BigInteger)y), PellEquation.Fundamental(n));

    [Fact]
    public void EverySolutionSatisfiesTheEquation()
    {
        foreach (var n in new[] { 2, 13, 29, 94, 421 })
        {
            foreach (var (x, y) in PellEquation.Solutions(n, 4))
            {
                Assert.Equal(BigInteger.One, (x * x) - (n * y * y));
            }
        }
    }

    [Fact]
    public void LaterSolutionsGrow() => Assert.Equal([3, 17, 99], PellEquation.Solutions(2, 3).Select(s => (int)s.X));

    [Theory]
    [InlineData(4)]
    [InlineData(81)]
    public void PerfectSquaresAreRefused(int n) => Assert.Throws<ArgumentException>(() => PellEquation.Fundamental(n));

    [Theory]
    [InlineData(1)]
    [InlineData(1_000_001)]
    public void OutOfRangeValuesAreRefused(int n) => Assert.Throws<ArgumentOutOfRangeException>(() => PellEquation.Fundamental(n));

    [Fact]
    public void ZeroSolutionsAreRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => PellEquation.Solutions(2, 0));
}
