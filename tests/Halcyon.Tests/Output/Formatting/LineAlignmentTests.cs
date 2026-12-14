using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class LineAlignmentTests
{
    [Theory]
    [InlineData(GreetingAlignment.Right, 8, ".", "...Hello")]
    [InlineData(GreetingAlignment.Center, 9, "-", "--Hello")]
    [InlineData(GreetingAlignment.Left, 20, "-", "Hello")]
    public void Place_PadsWithTheFillCharacter(GreetingAlignment kind, int width, string fill, string expected) =>
        Assert.Equal(expected, new LineAlignment(kind, width, fill[0]).Place("Hello"));

    [Fact]
    public void Fill_DefaultsToASpace() =>
        Assert.Equal(' ', new LineAlignment(GreetingAlignment.Right, 8).Fill);

    [Theory]
    [InlineData(GreetingAlignment.Left, 20, "Hello")]
    [InlineData(GreetingAlignment.Right, 20, "               Hello")]
    [InlineData(GreetingAlignment.Center, 20, "       Hello")]
    [InlineData(GreetingAlignment.Center, 11, "   Hello")]
    [InlineData(GreetingAlignment.Center, 10, "  Hello")]
    public void Place_PadsOnTheLeft(GreetingAlignment kind, int width, string expected) =>
        Assert.Equal(expected, new LineAlignment(kind, width).Place("Hello"));

    [Theory]
    [InlineData(GreetingAlignment.Center)]
    [InlineData(GreetingAlignment.Right)]
    public void Place_LeavesALineAsWideAsTheWidthAlone(GreetingAlignment kind)
    {
        Assert.Equal("Hello", new LineAlignment(kind, 5).Place("Hello"));
        Assert.Equal("Hello", new LineAlignment(kind, 3).Place("Hello"));
    }

    [Fact]
    public void Place_CountsWhatAPersonSeesAsACharacter() =>
        Assert.Equal("    \u4f60\u597d", new LineAlignment(GreetingAlignment.Right, 6).Place("\u4f60\u597d"));

    [Fact]
    public void Place_NeverAddsTrailingSpace() =>
        Assert.False(new LineAlignment(GreetingAlignment.Center, 40).Place("Hello").EndsWith(' '));

    [Fact]
    public void Place_RejectsNull() =>
        Assert.Equal("line", Assert.Throws<ArgumentNullException>(() => LineAlignment.None.Place(null!)).ParamName);

    private sealed class Fixed(string text) : IGreetingFormatter
    {
        public string Format(Greeting value) => text;
    }

    [Fact]
    public void Apply_ForLeft_ReturnsTheSameFormatter()
    {
        var inner = new Fixed("Hello");

        Assert.Same(inner, LineAlignment.None.Apply(inner));
    }

    [Fact]
    public void Apply_ForRight_PlacesWhatTheInnerFormatterProduces() =>
        Assert.Equal("  Hello", new LineAlignment(GreetingAlignment.Right, 7).Apply(new Fixed("Hello")).Format(Greeting.HelloWorld));

    [Fact]
    public void Apply_RejectsNull() =>
        Assert.Equal("formatter", Assert.Throws<ArgumentNullException>(() => LineAlignment.None.Apply(null!)).ParamName);

    [Fact]
    public void AlignedFormatter_RejectsMissingParts()
    {
        var right = new LineAlignment(GreetingAlignment.Right, 7);

        Assert.Equal("inner", Assert.Throws<ArgumentNullException>(() => new AlignedGreetingFormatter(null!, right)).ParamName);
        Assert.Equal("alignment", Assert.Throws<ArgumentNullException>(() => new AlignedGreetingFormatter(new Fixed("x"), null!)).ParamName);
    }
}
