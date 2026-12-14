using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ChineseRemainderTests
{
    private static ChineseRemainder.Congruence[] Of(params (int R, int M)[] raw) => [.. raw.Select(pair => new ChineseRemainder.Congruence(pair.R, pair.M))];

    [Fact]
    public void TheClassicSystemHasSolution23Modulo105()
    {
        var solution = ChineseRemainder.Solve(Of((2, 3), (3, 5), (2, 7)));

        Assert.Equal(new ChineseRemainder.Congruence(23, 105), solution);
    }

    [Fact]
    public void ModuliThatShareFactorsStillSolveWhenConsistent()
    {
        Assert.Equal(new ChineseRemainder.Congruence(9, 12), ChineseRemainder.Solve(Of((1, 4), (3, 6))));
        Assert.Equal(new ChineseRemainder.Congruence(13, 18), ChineseRemainder.Solve(Of((1, 6), (4, 9))));
    }

    [Fact]
    public void ContradictoryCongruencesHaveNoSolution() => Assert.Null(ChineseRemainder.Solve(Of((1, 2), (0, 4))));

    [Fact]
    public void ASingleCongruenceIsItsOwnSolution() => Assert.Equal(new ChineseRemainder.Congruence(2, 5), ChineseRemainder.Solve(Of((2, 5))));

    [Fact]
    public void ModulusOneAcceptsEverything() => Assert.Equal(new ChineseRemainder.Congruence(2, 5), ChineseRemainder.Solve(Of((0, 1), (2, 5))));

    [Fact]
    public void SolutionsSatisfyEveryCongruenceForRandomCoprimeAndNonCoprimeModuli()
    {
        var random = new Random(3);
        for (var round = 0; round < 200; round++)
        {
            var moduli = Enumerable.Range(0, 3).Select(_ => random.Next(1, 40)).ToArray();
            var x = random.Next(0, 5000);
            var system = moduli.Select(modulus => new ChineseRemainder.Congruence(x % modulus, modulus)).ToArray();

            var solution = ChineseRemainder.Solve(system);

            Assert.NotNull(solution);
            Assert.All(system, congruence => Assert.Equal(congruence.Remainder, solution.Value.Remainder % congruence.Modulus));
            Assert.Equal(x % (int)solution.Value.Modulus, (int)solution.Value.Remainder);
        }
    }

    [Fact]
    public void BigModuliWork()
    {
        var solution = ChineseRemainder.Solve([ChineseRemainder.Parse("5:1000000007"), ChineseRemainder.Parse("3:998244353")])!.Value;

        Assert.Equal(5, solution.Remainder % 1_000_000_007);
        Assert.Equal(3, solution.Remainder % 998_244_353);
        Assert.Equal(new BigInteger(1_000_000_007) * 998_244_353, solution.Modulus);
    }

    [Fact]
    public void ParseReducesTheRemainder() => Assert.Equal(new ChineseRemainder.Congruence(2, 5), ChineseRemainder.Parse("12:5"));

    [Theory]
    [InlineData("3")]
    [InlineData("a:3")]
    [InlineData("1:0")]
    [InlineData("-1:3")]
    [InlineData("1:2:3")]
    public void ParseRefusesBadCongruences(string text) => Assert.Throws<FormatException>(() => ChineseRemainder.Parse(text));

    [Fact]
    public void SolveRefusesBadCounts()
    {
        Assert.Throws<ArgumentException>(() => ChineseRemainder.Solve([]));
        Assert.Throws<ArgumentException>(() => ChineseRemainder.Solve(new ChineseRemainder.Congruence[ChineseRemainder.MostCongruences + 1]));
    }
}
