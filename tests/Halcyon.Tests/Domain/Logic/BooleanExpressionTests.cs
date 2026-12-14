using Halcyon.Domain.Logic;

namespace Halcyon.Tests.Domain.Logic;

public class BooleanExpressionTests
{
    private static bool[] Results(string text) => [.. BooleanExpression.Parse(text).Table().Select(row => row.Result)];

    [Fact]
    public void VariablesAppearInOrderOfFirstUse() => Assert.Equal(["q", "p", "r"], BooleanExpression.Parse("q and p or not r and q").Variables);

    [Theory]
    [InlineData("a and b", new[] { false, false, false, true })]
    [InlineData("a or b", new[] { false, true, true, true })]
    [InlineData("a xor b", new[] { false, true, true, false })]
    [InlineData("a -> b", new[] { true, true, false, true })]
    [InlineData("a <-> b", new[] { true, false, false, true })]
    [InlineData("not a", new[] { true, false })]
    public void OperatorsHaveTheirTruthTables(string text, bool[] expected) => Assert.Equal(expected, Results(text));

    [Theory]
    [InlineData("a & b", "a and b")]
    [InlineData("a && b", "a and b")]
    [InlineData("a | b", "a or b")]
    [InlineData("a || b", "a or b")]
    [InlineData("a ^ b", "a xor b")]
    [InlineData("!a", "not a")]
    [InlineData("~a", "not a")]
    [InlineData("a => b", "a implies b")]
    [InlineData("a <=> b", "a iff b")]
    [InlineData("A AND B", "a and b")]
    public void SymbolsAndWordsAreInterchangeable(string symbols, string words) => Assert.Equal(Results(words), Results(symbols));

    [Fact]
    public void AndBindsTighterThanXorTighterThanOr() => Assert.Equal(Results("a or (b xor (c and d))"), Results("a or b xor c and d"));

    [Fact]
    public void ImplicationIsRightAssociative() => Assert.Equal(Results("a -> (b -> c)"), Results("a -> b -> c"));

    [Fact]
    public void ConstantsAreAccepted()
    {
        Assert.Equal([true], Results("true or false"));
        Assert.Equal([false], Results("1 and 0"));
        Assert.Empty(BooleanExpression.Parse("true").Variables);
    }

    [Fact]
    public void EvaluateTakesOneValuePerVariable()
    {
        var expression = BooleanExpression.Parse("a and not b");

        Assert.True(expression.Evaluate([true, false]));
        Assert.False(expression.Evaluate([true, true]));
        Assert.Throws<ArgumentException>(() => expression.Evaluate([true]));
    }

    [Fact]
    public void DeMorganLawsAreEquivalentAndAnImplicationIsNotItsConverse()
    {
        Assert.Null(BooleanExpression.Parse("not (a and b)").FindDifference(BooleanExpression.Parse("not a or not b")));
        var difference = BooleanExpression.Parse("a -> b").FindDifference(BooleanExpression.Parse("b -> a"))!;

        Assert.Equal(new Dictionary<string, bool> { ["a"] = false, ["b"] = true }, difference);
    }

    [Fact]
    public void EquivalenceUsesTheUnionOfVariables()
    {
        Assert.Null(BooleanExpression.Parse("a").FindDifference(BooleanExpression.Parse("a and (b or not b)")));
        Assert.NotNull(BooleanExpression.Parse("a").FindDifference(BooleanExpression.Parse("a and b")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a and")]
    [InlineData("(a or b")]
    [InlineData("a b")]
    [InlineData("a $ b")]
    [InlineData("and a")]
    [InlineData("2")]
    public void BadExpressionsAreRefused(string text) => Assert.Throws<FormatException>(() => BooleanExpression.Parse(text));

    [Fact]
    public void TooManyVariablesAreRefused() =>
        Assert.Throws<FormatException>(() => BooleanExpression.Parse(string.Join(" or ", Enumerable.Range(0, BooleanExpression.MostVariables + 1).Select(i => "v" + i))));

    [Fact]
    public void RenderTablePadsColumnsToTheVariableNamesAndClassifies()
    {
        Assert.Equal(
            ["alpha b | result", "0     0 | 1", "0     1 | 1", "1     0 | 0", "1     1 | 1", "contingent (3 of 4 rows true)"],
            BooleanExpression.Parse("alpha -> b").RenderTable());
        Assert.Equal(["result", "1", "tautology"], BooleanExpression.Parse("true").RenderTable());
        Assert.Equal("contradiction", BooleanExpression.Parse("a and not a").RenderTable()[^1]);
    }

    [Fact]
    public void DescribeComparisonNamesTheDifference()
    {
        Assert.Equal("equivalent", BooleanExpression.Parse("a or b").DescribeComparison(BooleanExpression.Parse("b or a")));
        Assert.Equal("not equivalent: they differ when a=0, b=1", BooleanExpression.Parse("a -> b").DescribeComparison(BooleanExpression.Parse("b -> a")));
    }
}
