using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class CnfFormulaTests
{
    private const string Example = "a b\n-a c\n-b -c\n";

    private static bool Satisfies(CnfFormula formula, string text, bool[] model) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries).All(line =>
            line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any(word =>
            {
                var negative = word.StartsWith('-');
                var index = formula.Variables.ToList().IndexOf(negative ? word[1..] : word);
                return model[index] != negative;
            }));

    [Fact]
    public void ParseReadsVariablesInOrderOfAppearance()
    {
        var formula = CnfFormula.Parse("# comment\nq | !p ,r\n~r p\n");

        Assert.Equal(["q", "p", "r"], formula.Variables);
        Assert.Equal(2, formula.ClauseCount);
    }

    [Fact]
    public void SolveFindsAModelThatSatisfiesEveryClause()
    {
        var formula = CnfFormula.Parse(Example);
        var model = formula.Solve()!;

        Assert.True(Satisfies(formula, Example, model));
        Assert.Equal("a -b c", formula.Format(model));
    }

    [Fact]
    public void AContradictionHasNoModel()
    {
        var formula = CnfFormula.Parse("a\n-a\n");

        Assert.Null(formula.Solve());
        Assert.Equal(BigInteger.Zero, formula.CountModels());
        Assert.Empty(formula.Enumerate(5));
    }

    [Fact]
    public void ModelsAreCountedAndListedConsistently()
    {
        var formula = CnfFormula.Parse(Example);

        Assert.Equal(new BigInteger(2), formula.CountModels());
        Assert.Equal(["a -b c", "-a b -c"], formula.Enumerate(10).Select(formula.Format));
    }

    [Fact]
    public void UnconstrainedVariablesMultiplyTheCount()
    {
        var formula = CnfFormula.Parse("a b\nc -c\n");

        Assert.Equal(new BigInteger(6), formula.CountModels());
        Assert.Equal(6, formula.Enumerate(100).Select(formula.Format).Distinct().Count());
    }

    [Fact]
    public void EnumerateHonoursTheLimit() => Assert.Equal(3, CnfFormula.Parse("a b c d\n").Enumerate(3).Count);

    [Fact]
    public void ManyFreeVariablesAreCountedWithoutListingThem()
    {
        var formula = CnfFormula.Parse("a -a\nb\nc d e f g h i j k l m n o p q r s t u v w x y z\n");

        Assert.Equal((BigInteger.Pow(2, 24) - 1) * 2, formula.CountModels());
    }

    [Fact]
    public void ItAgreesWithBruteForceOnRandomFormulas()
    {
        var random = new Random(11);
        for (var round = 0; round < 40; round++)
        {
            var lines = Enumerable.Range(0, 6).Select(_ => string.Join(' ', Enumerable.Range(0, random.Next(1, 4)).Select(_ => (random.Next(2) == 0 ? "-" : string.Empty) + "xyzw"[random.Next(4)])));
            var text = string.Join('\n', lines) + "\n";
            var formula = CnfFormula.Parse(text);
            var n = formula.Variables.Count;
            var expected = Enumerable.Range(0, 1 << n).Count(mask => Satisfies(formula, text, [.. Enumerable.Range(0, n).Select(bit => (mask >> bit & 1) == 1)]));

            Assert.Equal(expected, (int)formula.CountModels());
            Assert.Equal(expected > 0, formula.Solve() is not null);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("# only a comment\n")]
    [InlineData("a -\n")]
    [InlineData("a --b\n")]
    public void BadFormulasAreRefused(string text) => Assert.Throws<FormatException>(() => CnfFormula.Parse(text));

    [Fact]
    public void TooManyVariablesAreRefused() =>
        Assert.Throws<FormatException>(() => CnfFormula.Parse(string.Join(' ', Enumerable.Range(0, CnfFormula.MostVariables + 1).Select(i => "v" + i))));
}
