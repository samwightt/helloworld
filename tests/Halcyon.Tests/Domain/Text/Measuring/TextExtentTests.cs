using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Tests.Domain.Text.Measuring;

public class TextExtentTests
{
    [Theory]
    [InlineData("", 1, false)]
    [InlineData("abc", 3, false)]
    [InlineData("abcd", 3, true)]
    [InlineData("ééé", 3, false)]
    [InlineData("éééé", 3, true)]
    public void Exceeds_CountsVisibleCharactersNotCodeUnits(string text, int limit, bool expected) =>
        Assert.Equal(expected, TextExtent.Exceeds(text, limit));

    [Theory]
    [InlineData("abc", 3, 0)]
    [InlineData("abcdef", 4, 2)]
    [InlineData("ééééé", 3, 2)]
    public void Over_SaysByHowManyVisibleCharactersTheTextIsOver(string text, int limit, int expected) =>
        Assert.Equal(expected, TextExtent.Over(text, limit));

    [Fact]
    public void Exceeds_NamesTheMissingTextAndTheBadLimit()
    {
        var missing = Assert.Throws<ArgumentNullException>(() => TextExtent.Exceeds(null!, 3));
        var limit = Assert.Throws<ArgumentOutOfRangeException>(() => TextExtent.Exceeds("abc", 0));

        Assert.Equal("text", missing.ParamName);
        Assert.Contains("A TextExtent needs a String", missing.Message);
        Assert.Contains("The limit a text is judged against must be positive, but was 0.", limit.Message);
    }

    [Fact]
    public void Overflow_RefusesALimitThatIsNotPositive() =>
        Assert.Contains("The limit a text overshoots must be positive", Assert.Throws<ArgumentOutOfRangeException>(() => TextExtent.Overflow("abc", -1)).Message);

    [Fact]
    public void Measure_AndOverflow_KeepTheirWording()
    {
        Assert.Equal(5, TextExtent.Measure("hello"));
        Assert.StartsWith("This is 2 too many. It starts \"hello\"", TextExtent.Overflow("hello", 3));
    }

    [Theory]
    [InlineData("abc", 3)]
    [InlineData("abc", 10)]
    public void Overflow_RefusesATextThatDoesNotOverflow(string text, int limit)
    {
        var failure = Assert.Throws<ArgumentException>(() => TextExtent.Overflow(text, limit));

        Assert.Equal("text", failure.ParamName);
        Assert.Contains("there is no overflow to explain", failure.Message);
    }
}
