using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class LineFrameTests
{
    private sealed class Fixed(string text) : IGreetingFormatter
    {
        public string Format(Greeting value) => text;
    }

    [Theory]
    [InlineData("> ", "", "> Hello")]
    [InlineData("", " <", "Hello <")]
    [InlineData("* ", " *", "* Hello *")]
    public void Surround_PutsTheFrameAroundTheLine(string prefix, string suffix, string expected) =>
        Assert.Equal(expected, new LineFrame(prefix, suffix).Surround("Hello"));

    [Fact]
    public void None_IsEmptyAndChangesNothing()
    {
        Assert.True(LineFrame.None.IsEmpty);
        Assert.Equal("Hello", LineFrame.None.Surround("Hello"));
    }

    [Fact]
    public void AFrameWithAPartIsNotEmpty()
    {
        Assert.False(new LineFrame("-", "").IsEmpty);
        Assert.False(new LineFrame("", "-").IsEmpty);
    }

    [Fact]
    public void Surround_RejectsNull() =>
        Assert.Equal("line", Assert.Throws<ArgumentNullException>(() => LineFrame.None.Surround(null!)).ParamName);

    [Fact]
    public void Apply_ForAnEmptyFrame_ReturnsTheSameFormatter()
    {
        var inner = new Fixed("Hello");

        Assert.Same(inner, LineFrame.None.Apply(inner));
    }

    [Fact]
    public void Apply_FramesWhatTheInnerFormatterProduces() =>
        Assert.Equal("> Hello", new LineFrame("> ", "").Apply(new Fixed("Hello")).Format(Greeting.HelloWorld));

    [Fact]
    public void Apply_RejectsNull() =>
        Assert.Equal("formatter", Assert.Throws<ArgumentNullException>(() => LineFrame.None.Apply(null!)).ParamName);

    [Fact]
    public void FramedFormatter_RejectsMissingParts()
    {
        var frame = new LineFrame("> ", "");

        Assert.Equal("inner", Assert.Throws<ArgumentNullException>(() => new FramedGreetingFormatter(null!, frame)).ParamName);
        Assert.Equal("frame", Assert.Throws<ArgumentNullException>(() => new FramedGreetingFormatter(new Fixed("x"), null!)).ParamName);
    }
}
