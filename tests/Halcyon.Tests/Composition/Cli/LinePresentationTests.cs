using Halcyon.Composition.Cli;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class LinePresentationTests
{
    private static readonly Greeting Ada = Greeting.Of(Salutation.Hello, new Recipient("Ada"));

    [Fact]
    public void ByDefault_HasNoFrameAndNoAlignment()
    {
        var presentation = new LinePresentation(GreetingLayout.Classic);

        Assert.Equal(LineFrame.None, presentation.Frame);
        Assert.Equal(LineAlignment.None, presentation.Alignment);
        Assert.Same(GreetingLayout.Classic, presentation.Formatter);
    }

    [Fact]
    public void Formatter_LaysOutThenFramesThenAligns() =>
        Assert.Equal("    > Hello, Ada! <", new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", " <"), new LineAlignment(GreetingAlignment.Right, 19)).Formatter.Format(Ada));

    [Fact]
    public void WithLeadingText_GoesBeforeTheFramesPrefixAndKeepsTheRest()
    {
        var changed = new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", " <"), new LineAlignment(GreetingAlignment.Right, 30)).WithLeadingText("1. ");

        Assert.Equal(new LineFrame("1. > ", " <"), changed.Frame);
        Assert.Equal(GreetingAlignment.Right, changed.Alignment.Kind);
    }

    [Fact]
    public void WithLeadingText_WithNothing_ReturnsTheSamePresentation()
    {
        var presentation = new LinePresentation(GreetingLayout.Classic);

        Assert.Same(presentation, presentation.WithLeadingText(""));
    }

    [Fact]
    public void Equality_IsByValue() =>
        Assert.Equal(
            new LinePresentation(GreetingLayout.Classic, new LineFrame("a", "b")),
            new LinePresentation(GreetingLayout.Classic, new LineFrame("a", "b")));

    [Fact]
    public void Guards_RejectNulls()
    {
        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => new LinePresentation(null!)).ParamName);
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => new LinePresentation(GreetingLayout.Classic).WithLeadingText(null!)).ParamName);
    }
}
