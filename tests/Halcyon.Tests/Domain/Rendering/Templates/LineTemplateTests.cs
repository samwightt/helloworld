using System.Text;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Templates;

namespace Halcyon.Tests.Domain.Rendering.Templates;

public class LineTemplateTests
{
    [Fact]
    public void Framed_PutsFirstSeparatorSecondThenTerminator() =>
        Assert.Equal("Hello, World!", LineTemplate.Framed(Separator.CommaSpace(), Terminator.ExclamationMark()).Fill(LineParts.Of("Hello", "World")));

    [Fact]
    public void Framed_UsesTheSeparatorAndTerminatorItIsGiven() =>
        Assert.Equal("a; b?", LineTemplate.Framed(new Separator("; "), new Terminator("?")).Fill(LineParts.Of("a", "b")));

    [Fact]
    public void Framed_AgreesWithTheFramingOfTheSameMarks()
    {
        var framing = Framing.Of("-", ".");

        Assert.Equal(framing.Frame("x", "y"), framing.Frame(LineParts.Of("x", "y")));
    }

    [Fact]
    public void Of_AppendsTokensInTheOrderGiven() =>
        Assert.Equal("[b|a]", LineTemplate.Of([LineTokens.Literal("["), LineTokens.Second, LineTokens.Literal("|"), LineTokens.First, LineTokens.Literal("]")])
            .Fill(LineParts.Of("a", "b")));

    [Fact]
    public void Of_WithNoTokensMakesAnEmptyLine() =>
        Assert.Equal(string.Empty, LineTemplate.Of([]).Fill(LineParts.Of("a", "b")));

    [Fact]
    public void Fill_CanBeUsedRepeatedlyWithDifferentParts()
    {
        var template = LineTemplate.Framed(Separator.CommaSpace(), Terminator.ExclamationMark());

        Assert.Equal("Hi, you!", template.Fill(LineParts.Of("Hi", "you")));
        Assert.Equal("Yo, me!", template.Fill(LineParts.Of("Yo", "me")));
    }

    [Fact]
    public void Construction_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LineTemplate.Of(null!));
        Assert.Throws<ArgumentNullException>(() => LineTemplate.Of([null!]));
        Assert.Throws<ArgumentNullException>(() => LineTemplate.Framed(null!, Terminator.ExclamationMark()));
        Assert.Throws<ArgumentNullException>(() => LineTemplate.Framed(Separator.CommaSpace(), null!));
        Assert.Throws<ArgumentNullException>(() => LineTemplate.Framed(Separator.CommaSpace(), Terminator.ExclamationMark()).Fill(null!));
    }

    [Fact]
    public void Tokens_RejectNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LineTokens.Literal(null!));
        Assert.Throws<ArgumentNullException>(() => LineTokens.First.AppendTo(null!, LineParts.Of("a", "b")));
        Assert.Throws<ArgumentNullException>(() => LineTokens.First.AppendTo(new StringBuilder(), null!));
        Assert.Throws<ArgumentNullException>(() => LineTokens.Second.AppendTo(new StringBuilder(), null!));
        Assert.Throws<ArgumentNullException>(() => LineTokens.Literal("x").AppendTo(null!, LineParts.Of("a", "b")));
    }

    [Fact]
    public void Tokens_AppendToTheLineTheyAreGiven()
    {
        var line = new StringBuilder("> ");

        var result = LineTokens.Second.AppendTo(line, LineParts.Of("a", "b"));

        Assert.Same(line, result);
        Assert.Equal("> b", line.ToString());
    }
}
