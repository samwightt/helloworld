using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class GrammarTests
{
    [Fact]
    public void ItExpandsReferences() =>
        Assert.Equal("the red fox", Grammar.Parse("top: the {colour} fox\ncolour: red").Generate("top", new Random(1)));

    [Fact]
    public void ItListsRulesInOrderAndIgnoresCommentsAndBlankLines()
    {
        var grammar = Grammar.Parse("# note\n\nb: x\r\n  a : y\n");

        Assert.Equal(["b", "a"], grammar.Rules);
    }

    [Fact]
    public void ItPicksEveryAlternativeSomeTime()
    {
        var grammar = Grammar.Parse("coin: heads | tails | edge");
        var random = new Random(5);
        var seen = Enumerable.Range(0, 100).Select(_ => grammar.Generate("coin", random)).ToHashSet();

        Assert.Equal(["edge", "heads", "tails"], seen.Order());
    }

    [Fact]
    public void TheSameSeedMakesTheSameText()
    {
        var grammar = Grammar.Parse("s: {a} {a} {a}\na: x | y | z");

        Assert.Equal(grammar.Generate("s", new Random(2)), grammar.Generate("s", new Random(2)));
    }

    [Fact]
    public void BracesCanBeLiteral() => Assert.Equal("{x}", Grammar.Parse("a: {{x}}").Generate("a", new Random(1)));

    [Fact]
    public void RulesMayBeEmptyAlternatives() => Assert.Equal("", Grammar.Parse("a:").Generate("a", new Random(1)));

    [Fact]
    public void RecursionWithAWayOutTerminates() =>
        Assert.Contains("x", Grammar.Parse("a: x | {a}{a}").Generate("a", new Random(3)));

    [Fact]
    public void RunawayRecursionIsStopped() =>
        Assert.Contains("keeps expanding", Assert.Throws<InvalidOperationException>(() => Grammar.Parse("a: {a}").Generate("a", new Random(1))).Message);

    [Theory]
    [InlineData("", "no rules")]
    [InlineData("# only a comment", "no rules")]
    [InlineData("just words", "Line 1: expected 'name: alternative")]
    [InlineData(": x", "Line 1: expected")]
    [InlineData("two words: x", "Line 1: expected")]
    [InlineData("a: x\na: y", "Line 2: the rule 'a' is already defined")]
    [InlineData("a: {b}", "Line 1: there is no rule named 'b'")]
    [InlineData("a: x\nb: {a", "Line 2: The '{' at position 1 is never closed")]
    public void BadGrammarsAreRefused(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => Grammar.Parse(text)).Message);

    [Fact]
    public void BadArgumentsAreRefused()
    {
        var grammar = Grammar.Parse("a: x");

        Assert.Throws<ArgumentNullException>(() => Grammar.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => grammar.Generate(null!, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => grammar.Generate("a", null!));
        Assert.Contains("The rules are: a", Assert.Throws<ArgumentException>(() => grammar.Generate("z", new Random(1))).Message);
    }
}
