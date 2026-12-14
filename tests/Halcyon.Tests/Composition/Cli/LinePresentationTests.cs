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
    public void Formatter_WithAnIndent_PutsTheSpacesFirst() =>
        Assert.Equal("   1. > Hello, Ada! <", new LinePresentation(GreetingLayout.Classic, new LineFrame("1. > ", " <"), null, LineFormat.Text, 3).Formatter.Format(Ada));

    [Fact]
    public void WithLeadingText_KeepsTheIndent() =>
        Assert.Equal(2, new LinePresentation(GreetingLayout.Classic, null, null, LineFormat.Text, 2).WithLeadingText("1. ").Indent);

    [Fact]
    public void Indent_DefaultsToNothingAndCannotBeNegative()
    {
        Assert.Equal(0, new LinePresentation(GreetingLayout.Classic).Indent);
        Assert.Equal("indent", Assert.Throws<ArgumentOutOfRangeException>(() => new LinePresentation(GreetingLayout.Classic, null, null, LineFormat.Text, -1)).ParamName);
    }

    [Fact]
    public void WithLeadingText_GoesBeforeTheFramesPrefixAndKeepsTheRest()
    {
        var changed = new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", " <"), new LineAlignment(GreetingAlignment.Right, 30)).WithLeadingText("1. ");

        Assert.Equal(new LineFrame("1. > ", " <"), changed.Frame);
        Assert.Equal(GreetingAlignment.Right, changed.Alignment.Kind);
    }

    [Fact]
    public void ByDefault_IsTextFormat() =>
        Assert.Equal(LineFormat.Text, new LinePresentation(GreetingLayout.Classic).Format);

    [Fact]
    public void JsonFormat_IgnoresTheLayoutAndStillFrames()
    {
        var presentation = new LinePresentation(new GreetingLayout(" - ", "?"), new LineFrame("> ", ""), null, LineFormat.Json);

        Assert.Equal("> {\"salutation\":\"Hello\",\"recipient\":\"Ada\",\"text\":\"Hello, Ada!\"}", presentation.Formatter.Format(Ada));
    }

    [Fact]
    public void WithLeadingText_KeepsTheFormat() =>
        Assert.Equal(LineFormat.Json, new LinePresentation(GreetingLayout.Classic, null, null, LineFormat.Json).WithLeadingText("1. ").Format);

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

    [Fact]
    public void Formatter_WithAClip_CutsTheFinishedLine() =>
        Assert.Equal("  Hell...", new LinePresentation(GreetingLayout.Classic, null, null, LineFormat.Text, 2) { Clip = 9 }.Formatter.Format(Greeting.Of(Salutation.Hello, new Recipient("Ada"))));

    [Fact]
    public void WithLeadingText_KeepsTheClip() =>
        Assert.Equal(7, new LinePresentation(GreetingLayout.Classic) { Clip = 7 }.WithLeadingText("1. ").Clip);

    [Fact]
    public void Formatter_WithPersonalTemplates_WritesThosePeoplesLinesFromThem()
    {
        Assert.True(Halcyon.Output.Formatting.TemplateGreetingFormatter.TryParse("Yo {name}", out var template, out _));
        var presentation = new LinePresentation(GreetingLayout.Classic) { Personal = new PersonalLines { Templates = [KeyValuePair.Create("Ada", template!)] } };
        Assert.Equal("Yo Ada", presentation.Formatter.Format(Greeting.Of(Salutation.Hello, new Recipient("Ada"))));
        Assert.Equal("Hello, Bo!", presentation.Formatter.Format(Greeting.Of(Salutation.Hello, new Recipient("Bo"))));
        Assert.Single(presentation.WithLeadingText("1. ").Personal.Templates);
    }
}
