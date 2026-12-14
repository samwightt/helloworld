using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting.Stacking;

namespace Halcyon.Tests.Output.Formatting.Decorators;

public class BoundedTextFormatterTests
{
    private sealed class Formatter(string? text) : ITextFormatter<string>
    {
        public string Format(string value) => text!;
    }

    private static BoundedTextFormatter<string> Over(string? text) => BoundedTextFormatter<string>.Over(new Formatter(text));

    [Fact]
    public void Format_PassesALineOfExactlyTheLongestLength()
    {
        var line = new string('a', BoundedTextFormatter<string>.LongestLine);

        Assert.Equal(line, Over(line).Format("x"));
    }

    [Fact]
    public void Format_QuotesHowTheOverlongLineStartsAndWhereItGoesOver()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            Over("start-" + new string('a', BoundedTextFormatter<string>.LongestLine)).Format("x"));

        Assert.Contains("It starts \"start-aaa", failure.Message);
        Assert.Contains("too many", failure.Message);
    }

    [Fact]
    public void Format_AcceptsWideTextWhoseUtf16LengthIsOverTheLimitButWhoseVisibleLengthIsNot()
    {
        var wide = string.Concat(Enumerable.Repeat("\U0001F600", BoundedTextFormatter<string>.LongestLine));

        Assert.Equal(wide, Over(wide).Format("x"));
    }

    [Fact]
    public void Format_NamesTheFormatterWhenItReturnsNoText()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Over(null).Format("x"));

        Assert.Contains("returned no text. It returned nothing itself.", failure.Message);
        Assert.Contains("Formatter", failure.Message);
    }

    [Fact]
    public void Format_RefusesOneCharacterMoreAndSaysByHowMuch()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            Over(new string('a', BoundedTextFormatter<string>.LongestLine + 1)).Format("x"));

        Assert.Contains("a line of 465 characters, 1 more than the 464 a line may have", failure.Message);
        Assert.Contains("Formatter", failure.Message);
    }

    [Fact]
    public void Format_CountsVisibleCharactersNotCodeUnits()
    {
        var emoji = string.Concat(Enumerable.Repeat("👍🏽", BoundedTextFormatter<string>.LongestLine));

        Assert.Equal(emoji, Over(emoji).Format("x"));
    }

    [Fact]
    public void Format_RefusesNoText() =>
        Assert.Throws<InvalidOperationException>(() => Over(null).Format("x"));

    [Fact]
    public void TheStandardStack_IncludesTheBoundedLayerBetweenCheckedAndTheRest()
    {
        var layers = new[] { Explanations.Of(TextFormatterLayers.Checked), Explanations.Of(TextFormatterLayers.Bounded) };

        Assert.Equal(["Checked", "Bounded"], layers);
        Assert.Throws<InvalidOperationException>(() =>
            FormatterStack.Safe<string>(new Formatter(new string('b', 500))).Format("x"));
    }

    [Fact]
    public void Format_SaysWhichRequestWasRejected()
    {
        var empty = BoundedTextFormatter<string>.Over(new Formatter(null));
        var tooLong = BoundedTextFormatter<string>.Over(new Formatter(new string('x', BoundedTextFormatter<string>.LongestLine + 1)));

        Assert.Throws<InvalidOperationException>(() => empty.Format("a"));
        var second = Assert.Throws<InvalidOperationException>(() => empty.Format("a"));
        Assert.Throws<InvalidOperationException>(() => tooLong.Format("a"));
        var again = Assert.Throws<InvalidOperationException>(() => tooLong.Format("a"));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
        Assert.EndsWith("(request 2, after 1 earlier failure)", again.Message);
    }
}
