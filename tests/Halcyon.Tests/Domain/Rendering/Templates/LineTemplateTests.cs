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

    [Fact]
    public void LengthFor_MatchesWhatEachTokenAppends()
    {
        var parts = LineParts.Of("Hello", "World");
        ILineToken[] tokens = [LineTokens.First, LineTokens.Second, LineTokens.Literal(", "), LineTokens.Literal(string.Empty)];

        foreach (var token in tokens)
        {
            Assert.Equal(token.AppendTo(new StringBuilder(), parts).Length, token.LengthFor(parts));
        }
    }

    [Fact]
    public void LengthFor_RejectsMissingParts()
    {
        Assert.Throws<ArgumentNullException>(() => LineTokens.First.LengthFor(null!));
        Assert.Throws<ArgumentNullException>(() => LineTokens.Second.LengthFor(null!));
    }

    [Fact]
    public void Fill_ProducesTheSameLineWhetherPartsAreShortOrLong()
    {
        var template = LineTemplate.Framed(Separator.CommaSpace(), Terminator.ExclamationMark());
        var long_ = new string('x', 200);

        Assert.Equal($"{long_}, {long_}!", template.Fill(LineParts.Of(long_, long_)));
        Assert.Equal(", !", template.Fill(LineParts.Of(string.Empty, string.Empty)));
    }

    [Fact]
    public void Of_RefusesASlotUsedTwice()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => LineTemplate.Of([LineTokens.First, LineTokens.Literal("-"), LineTokens.First]));

        Assert.Equal("A line template may use each slot once. Repeated: first part. Template: {first}-{first}.", failure.Message);
    }

    [Fact]
    public void Of_NamesEveryRepeatedSlot()
    {
        var failure = Assert.Throws<InvalidOperationException>(
            () => LineTemplate.Of([LineTokens.Second, LineTokens.Second, LineTokens.First, LineTokens.First]));

        Assert.Equal("A line template may use each slot once. Repeated: first part, second part. Template: {second}{second}{first}{first}.", failure.Message);
    }

    [Fact]
    public void Of_AllowsTheSameLiteralTwiceAndTemplatesWithoutSlots()
    {
        var dash = LineTokens.Literal("-");

        Assert.Equal("--", LineTemplate.Of([dash, dash]).Fill(LineParts.Of("a", "b")));
        Assert.Equal("a", LineTemplate.Of([LineTokens.First]).Fill(LineParts.Of("a", "b")));
    }

    [Fact]
    public void Slots_ListsFirstThenSecondWithTheirNames()
    {
        Assert.Equal(["first part", "second part"], LineTokens.Slots.Select(slot => slot.Name));
        Assert.Same(LineTokens.First, LineTokens.Slots[0].Token);
        Assert.Same(LineTokens.Second, LineTokens.Slots[1].Token);
    }

    [Fact]
    public void Of_FillsTheSameLineWhetherOrNotLiteralsSitSideBySide()
    {
        var split = LineTemplate.Of([LineTokens.Literal("<"), LineTokens.Literal(""), LineTokens.Literal("<"), LineTokens.First, LineTokens.Literal(""), LineTokens.Second, LineTokens.Literal(">"), LineTokens.Literal(">")]);
        var joined = LineTemplate.Of([LineTokens.Literal("<<"), LineTokens.First, LineTokens.Second, LineTokens.Literal(">>")]);
        var parts = LineParts.Of("a", "b");

        Assert.Equal("<<ab>>", split.Fill(parts));
        Assert.Equal(joined.Fill(parts), split.Fill(parts));
    }

    [Fact]
    public void Of_StillRefusesARepeatedSlotWhenLiteralsAreMerged() =>
        Assert.Throws<InvalidOperationException>(() => LineTemplate.Of([LineTokens.First, LineTokens.Literal("-"), LineTokens.Literal("-"), LineTokens.First]));

    private sealed class LyingToken(int promised, string appended) : ILineToken
    {
        public string Describe() => "<lying>";

        public System.Text.StringBuilder AppendTo(System.Text.StringBuilder line, LineParts parts) => line.Append(appended);

        public int LengthFor(LineParts parts) => promised;
    }

    [Fact]
    public void Fill_RefusesATokenThatAppendsMoreThanItPromisedAndNamesTheTemplate()
    {
        var template = LineTemplate.Of([LineTokens.First, new LyingToken(1, "much longer")]);

        var failure = Assert.Throws<InvalidOperationException>(() => template.Fill(LineParts.Of("a", "b")));

        Assert.Contains("promised 2 characters but appended 12", failure.Message);
        Assert.Contains("LineTemplate", failure.Message);
    }

    [Fact]
    public void Fill_RefusesATokenThatAppendsLessThanItPromised() =>
        Assert.Throws<InvalidOperationException>(() => LineTemplate.Of([new LyingToken(5, "")]).Fill(LineParts.Of("a", "b")));

    [Fact]
    public void Fill_AcceptsTokensThatKeepTheirPromise() =>
        Assert.Equal("xyz", LineTemplate.Of([new LyingToken(3, "xyz")]).Fill(LineParts.Of("a", "b")));

    [Fact]
    public void Describe_DrawsTheLineWithSlotsInBraces()
    {
        var template = LineTemplate.Framed(new Separator(", "), new Terminator("!"));

        Assert.Equal("{first}, {second}!", template.Describe());
        Assert.Equal(string.Empty, LineTemplate.Of([]).Describe());
    }

    [Fact]
    public void Describe_CutsAVeryLongTemplateShort()
    {
        var picture = LineTemplate.Of([LineTokens.Literal(new string('x', 200)), LineTokens.First]).Describe();

        Assert.Equal(80, picture.Length);
        Assert.EndsWith("…", picture);
    }

    [Fact]
    public void Fill_WhenATokenLiesAboutItsLength_PicturesTheTemplateInTheMessage()
    {
        var template = LineTemplate.Of([LineTokens.Literal("<"), new LyingToken(3, "ab"), LineTokens.First]);

        var failure = Assert.Throws<InvalidOperationException>(() => template.Fill(LineParts.Of("a", "b")));

        Assert.Contains("the line template <<lying>{first} promised", failure.Message);
    }

    [Fact]
    public void Fill_WhenATokenLiesAboutItsLength_NamesThatToken()
    {
        var template = LineTemplate.Of([LineTokens.Literal("<"), LineTokens.First, new LyingToken(3, "ab")]);

        var failure = Assert.Throws<InvalidOperationException>(() => template.Fill(LineParts.Of("a", "b")));

        Assert.Contains("Token 3 (<lying>) promised 3 characters but appended 2.", failure.Message);
    }
}
