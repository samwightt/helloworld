using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class PseudoRandomTests
{
    private static ulong[] Draw(GeneratorKind kind, ulong seed, int count) => [.. PseudoRandom.Draw(kind, seed, count)];

    [Fact]
    public void SplitMix64MatchesTheReferenceVector() =>
        Assert.Equal([0xE220A8397B1DCDAFUL, 0x6E789E6AA1B965F4UL, 0x06C45D188009454FUL], Draw(GeneratorKind.SplitMix64, 0, 3));

    [Fact]
    public void Xorshift32MatchesTheReferenceVector() => Assert.Equal([270369UL, 67634689UL, 2647435461UL], Draw(GeneratorKind.Xorshift32, 1, 3));

    [Fact]
    public void RanduMatchesTheKnownSequence() => Assert.Equal([65539UL, 393225UL, 1769499UL], Draw(GeneratorKind.Randu, 1, 3));

    [Fact]
    public void Pcg32MatchesTheReferenceVector() => Assert.Equal([0xa15c02b7UL, 0x7b47f409UL, 0xba1d3330UL], Draw(GeneratorKind.Pcg32, 42, 3));

    [Fact]
    public void MiddleSquareFollowsVonNeumannsRecipe() => Assert.Equal([5227UL, 3215UL, 3362UL], Draw(GeneratorKind.MiddleSquare, 1234, 3));

    [Fact]
    public void AnsiCStepsTheStandardFormula() =>
        Assert.Equal([((1103515245UL * 1) + 12345) % (1UL << 31)], Draw(GeneratorKind.AnsiC, 1, 1));

    [Fact]
    public void ZeroIsAValidSeedForXorshiftBecauseItIsRepaired() => Assert.NotEqual(0UL, Draw(GeneratorKind.Xorshift32, 0, 1)[0]);

    [Fact]
    public void RanduStaysOddAndBelowTwoToThe31()
    {
        var values = Draw(GeneratorKind.Randu, 6, 1000);
        Assert.All(values, value => Assert.True(value % 2 == 1 && value < (1UL << 31)));
    }

    [Fact]
    public void MiddleSquareDegeneratesToZero() => Assert.Equal(0UL, Draw(GeneratorKind.MiddleSquare, 1000, 20)[^1]);

    [Theory]
    [InlineData((int)GeneratorKind.SplitMix64)]
    [InlineData((int)GeneratorKind.Pcg32)]
    [InlineData((int)GeneratorKind.Xorshift32)]
    [InlineData((int)GeneratorKind.AnsiC)]
    [InlineData((int)GeneratorKind.Randu)]
    [InlineData((int)GeneratorKind.MiddleSquare)]
    public void OutputsStayBelowTheLimitAndAreRepeatable(int kind)
    {
        var generator = (GeneratorKind)kind;
        var first = Draw(generator, 7, 200);
        Assert.Equal(first, Draw(generator, 7, 200));
        Assert.All(first, value => Assert.True(value < PseudoRandom.Limit(generator)));
    }

    [Fact]
    public void ScatterHasTheRequestedShapeAndMarksPoints()
    {
        var rows = PseudoRandom.Scatter(GeneratorKind.SplitMix64, PseudoRandom.Draw(GeneratorKind.SplitMix64, 1, 500), 30, 10);
        Assert.Equal(10, rows.Count);
        Assert.All(rows, row => Assert.Equal(30, row.Length));
        Assert.Contains(rows, row => row.Any(character => character != ' '));
    }

    [Fact]
    public void ScatterStacksRepeatedPoints()
    {
        var rows = PseudoRandom.Scatter(GeneratorKind.Xorshift32, [0, 0, 0, 0, 0, 0, 0], 4, 4);
        Assert.Equal('#', rows[^1][0]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100_001)]
    public void CountsAreBounded(int count) => Assert.Throws<ArgumentOutOfRangeException>(() => PseudoRandom.Draw(GeneratorKind.Pcg32, 1, count));

    [Theory]
    [InlineData(1, 5)]
    [InlineData(5, 1)]
    public void TinyGridsAreRefused(int width, int height) => Assert.Throws<ArgumentOutOfRangeException>(() => PseudoRandom.Scatter(GeneratorKind.Pcg32, [1, 2], width, height));
}
