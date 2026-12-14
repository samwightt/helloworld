using Halcyon.Domain.Text.Measuring;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Lines;

public class LineTextTests
{
    [Fact]
    public void ProblemsWith_IsEmptyForAPrintableLine() => Assert.Empty(LineText.ProblemsWith("Hello, 世界"));

    [Fact]
    public void ProblemsWith_ListsLineBreaksBeforeUnprintableCharacters() =>
        Assert.Equal(["a line feed at position 2", "U+001B (escape) at position 3"], LineText.ProblemsWith("a\n\u001b"));

    [Fact]
    public void ProblemsWith_ReportsOneKindWhenOnlyOneIsPresent()
    {
        Assert.Equal(["a carriage return at position 1"], LineText.ProblemsWith("\r"));
        Assert.Equal(["U+200B (zero width space) at position 2"], LineText.ProblemsWith("a​"));
    }

    [Fact]
    public void ProblemsWith_RejectsNull() => Assert.Throws<ArgumentNullException>(() => LineText.ProblemsWith(null!));

    [Fact]
    public void Say_JoinsProblemsOrSaysNothingIsWrong()
    {
        Assert.Equal("nothing wrong", LineText.Say([]));
        Assert.Equal("one", LineText.Say(["one"]));
        Assert.Equal("one and also two", LineText.Say(["one", "two"]));
        Assert.Throws<ArgumentNullException>(() => LineText.Say(null!));
    }

    [Fact]
    public void Require_ReturnsAPrintableLineUnchanged() => Assert.Equal("Hello, 世界", LineText.Require("Hello, 世界"));

    [Fact]
    public void Require_SaysEveryProblemAtOnceAndNamesTheParameter()
    {
        var failure = Assert.Throws<ArgumentException>(() => LineText.Require("a\n\u001b", "who"));

        Assert.Equal("who", failure.ParamName);
        Assert.Contains("Found a line feed at position 2 and also U+001B (escape) at position 3.", failure.Message);
    }

    [Fact]
    public void Require_RefusesNull() => Assert.Throws<ArgumentNullException>(() => LineText.Require(null));

    [Fact]
    public void RequireWithALimit_AcceptsExactlyTheLimitInVisibleCharacters()
    {
        Assert.Equal("abc", LineText.Require("abc", 3));
        Assert.Equal("\U0001F600\U0001F600", LineText.Require("\U0001F600\U0001F600", 2));
    }

    [Fact]
    public void RequireWithALimit_SaysByHowMuchALineIsTooLong() =>
        Assert.Contains("2 too many", Assert.Throws<ArgumentException>(() => LineText.Require("abcde", 3)).Message);

    [Fact]
    public void RequireWithALimit_StillRefusesUnprintableTextBeforeCountingIt() =>
        Assert.Contains("must be one printable line", Assert.Throws<ArgumentException>(() => LineText.Require("a\u001b", 99)).Message);

    [Fact]
    public void RequireWithALimit_RefusesALimitThatAdmitsNothing() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LineText.Require("a", 0));

    [Fact]
    public void Squeeze_MakesRunsOfWhiteSpaceOneSpaceAndTrimsTheEnds() =>
        Assert.Equal("a b c", LineText.Squeeze("  a\r\n b\t\tc \n"));

    [Fact]
    public void Squeeze_LeavesShortSingleLineTextAlone() => Assert.Equal("fine", LineText.Squeeze("fine", 10));

    [Fact]
    public void Squeeze_OfNothingStaysNothing() => Assert.Equal(string.Empty, LineText.Squeeze(" \n "));

    [Fact]
    public void Squeeze_CutsALongTextToTheLimitIncludingTheEllipsis()
    {
        var squeezed = LineText.Squeeze(new string('a', 50), 10);

        Assert.Equal(10, TextExtent.Measure(squeezed));
        Assert.Equal("aaaaaaaaa…", squeezed);
    }

    [Fact]
    public void Squeeze_NeverSplitsAnEmoji() =>
        Assert.Equal("\U0001F600\U0001F600…", LineText.Squeeze(string.Concat(Enumerable.Repeat("\U0001F600", 10)), 3));

    [Fact]
    public void Squeeze_RefusesNullAndAnEmptyLimit()
    {
        Assert.Throws<ArgumentNullException>(() => LineText.Squeeze(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => LineText.Squeeze("x", 0));
    }

    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("a\u001bb", "a·b")]
    [InlineData("\u202eevil", "·evil")]
    [InlineData("a\nb  c", "a b c")]
    [InlineData("\u0007\u0000", "··")]
    public void Safely_ShowsHiddenCharactersAsDotsAndSqueezesWhiteSpace(string text, string expected)
    {
        Assert.Equal(expected, LineText.Safely(text));
    }

    [Fact]
    public void Safely_ShortensLikeSqueeze()
    {
        Assert.Equal("ab…", LineText.Safely("ab\u001bcdef", 3).Replace("·", ""));
        Assert.Throws<ArgumentNullException>(() => LineText.Safely(null!));
    }

    [Theory]
    [InlineData(", ", ", ")]
    [InlineData(" ! ", " ! ")]
    [InlineData("a\u001bb", "a·b")]
    [InlineData("a\nb\r", "a·b·")]
    [InlineData("", "")]
    public void Verbatim_KeepsSpacesAndHidesTheRest(string text, string expected) =>
        Assert.Equal(expected, LineText.Verbatim(text));

    [Fact]
    public void Verbatim_CutsLongTextShortWithAnEllipsis() =>
        Assert.Equal("abc…", LineText.Verbatim("abcdefgh", 4));

    [Fact]
    public void Verbatim_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LineText.Verbatim(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => LineText.Verbatim("a", 0));
    }

    [Fact]
    public void NullInputs_SayWhatWasBeingDone()
    {
        Assert.Contains("what is wrong with a line", Assert.Throws<ArgumentNullException>(() => LineText.ProblemsWith(null!)).Message);
        Assert.Contains("Squeezing a line", Assert.Throws<ArgumentNullException>(() => LineText.Squeeze(null!)).Message);
        Assert.Contains("list of problems", Assert.Throws<ArgumentNullException>(() => LineText.Say(null!)).Message);
    }

    [Fact]
    public void Require_NamesTheHelperAndTheCallersArgument()
    {
        string? missing = null;

        var failure = Assert.Throws<ArgumentNullException>(() => LineText.Require(missing));

        Assert.Equal("missing", failure.ParamName);
        Assert.Contains("A LineText needs a String, and 'missing' was null.", failure.Message);
    }
}
