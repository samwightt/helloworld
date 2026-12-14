using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Assembly;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli.Assembly;

public class AssemblyTests
{
    private static Dictionary<string, string> Values(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var index = 0; index < pairs.Length; index += 2)
        {
            values[pairs[index]] = pairs[index + 1];
        }

        return values;
    }

    [Fact]
    public void Presentation_WithNothingGiven_IsTheDefaultLayout()
    {
        Assert.True(PresentationAssembly.TryRead(Values(), out var presentation, out var problem));
        Assert.Null(problem);
        Assert.Equal(GreetingRequest.Default.Layout, presentation.Layout);
        Assert.Equal(0, presentation.Indent);
        Assert.Null(presentation.Clip);
    }

    [Fact]
    public void Presentation_CombinesStyleOverridesFrameAndSizes()
    {
        Assert.True(PresentationAssembly.TryRead(Values("--style", "formal", "--terminator", "?", "--prefix", "* ", "--indent", "2", "--clip", "9"), out var presentation, out _));
        Assert.Equal("?", presentation.Layout.Terminator);
        Assert.Equal("* ", presentation.Frame.Prefix);
        Assert.Equal(2, presentation.Indent);
        Assert.Equal(9, presentation.Clip);
    }

    [Theory]
    [InlineData("--style", "bogus", "Unknown style 'bogus'.")]
    [InlineData("--indent", "99", "--indent needs a whole number")]
    [InlineData("--format", "toml", "Unknown format 'toml'.")]
    public void Presentation_ReportsTheFirstProblem(string option, string value, string start)
    {
        Assert.False(PresentationAssembly.TryRead(Values(option, value), out _, out var problem));
        Assert.StartsWith(start, problem);
    }

    [Fact]
    public void Delivery_WithNothingGiven_PrintsOnceToTheScreen()
    {
        Assert.True(Delivery.TryRead(Values(), out var delivery, out _));
        Assert.Equal(new Delivery(1, 0, null, false, LineNumbering.None, NumberSequence.Plain, null, null), delivery with { Target = null });
    }

    [Fact]
    public void Delivery_ReadsRepeatGapAndBanners()
    {
        Assert.True(Delivery.TryRead(Values("--repeat", "3", "--round-gap", "2", "--header", "Top", "--footer", "End", "--number", "dot", "--number-from", "5"), out var delivery, out _));
        Assert.Equal((3, 2, "Top", "End", 5), (delivery.Times, delivery.RoundGap, delivery.Header, delivery.Footer, delivery.Numbers.From));
        Assert.NotEqual(LineNumbering.None, delivery.Numbering);
    }

    [Theory]
    [InlineData("--repeat", "0")]
    [InlineData("--round-gap", "11")]
    public void Delivery_RefusesOutOfRangeCounts(string option, string value)
    {
        Assert.False(Delivery.TryRead(Values(option, value), out _, out var problem));
        Assert.StartsWith(option, problem);
    }

    [Fact]
    public void Greetings_WithNothingGiven_GreetTheWorld()
    {
        Assert.True(GreetingAssembly.TryRead(Values(), out var greetings, out _));
        Assert.Equal([Halcyon.Domain.Greeting.HelloWorld], greetings);
    }

    [Fact]
    public void Greetings_OpenWithSalutationOverDayPartOverLanguage()
    {
        Assert.True(GreetingAssembly.TryRead(Values("--language", "japanese", "--at", "9"), out var byHour, out _));
        Assert.Equal("Good morning", byHour[0].Salutation.ToString());
        Assert.True(GreetingAssembly.TryRead(Values("--language", "japanese", "--at", "9", "--salutation", "Yo"), out var chosen, out _));
        Assert.Equal("Yo", chosen[0].Salutation.ToString());
    }

    [Fact]
    public void Greetings_PerLineGroupsNames()
    {
        Assert.True(GreetingAssembly.TryRead(Values("--name", "A,B,C", "--per-line", "2"), out var greetings, out _));
        Assert.Equal(["A and B", "C"], greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Theory]
    [InlineData("--group", "each", "--per-line", "2", "--per-line already says")]
    [InlineData("--group", "bogus", "--name", "Ada", "Unknown group 'bogus'.")]
    [InlineData("--language", "klingon", "--name", "Ada", "Unknown language 'klingon'.")]
    [InlineData("--name", "Ada", "--case-for", "Ada=upper", "--case-for needs --group each")]
    [InlineData("--name", "Ada", "--language-for", "Ada=french", "--language-for needs --group each")]
    public void Greetings_ReportProblems(string firstOption, string firstValue, string secondOption, string secondValue, string? start = null)
    {
        var values = start is null ? Values(firstOption, firstValue) : Values(firstOption, firstValue, secondOption, secondValue);
        Assert.False(GreetingAssembly.TryRead(values, out _, out var problem));
        Assert.StartsWith(start ?? secondValue, problem);
    }

    [Fact]
    public void Request_AssemblesAllThreeParts()
    {
        Assert.True(RequestAssembly.TryRead(Values("--name", "Ada", "--prefix", "> ", "--repeat", "2", "--dry-run", "", "--summary", ""), out var request, out var problem));
        Assert.Null(problem);
        Assert.Equal(2, request!.Times);
        Assert.Equal("> ", request.Presentation.Frame.Prefix);
        Assert.True(request.DryRun);
        Assert.True(request.Summary);
    }

    [Fact]
    public void Request_ReportsAProblemFromAnyPart()
    {
        Assert.False(RequestAssembly.TryRead(Values("--repeat", "0"), out var request, out var problem));
        Assert.Null(request);
        Assert.StartsWith("--repeat", problem);
    }

    [Fact]
    public void Assemblies_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => PresentationAssembly.TryRead(null!, out _, out _));
        Assert.Throws<ArgumentNullException>(() => Delivery.TryRead(null!, out _, out _));
        Assert.Throws<ArgumentNullException>(() => GreetingAssembly.TryRead(null!, out _, out _));
        Assert.Throws<ArgumentNullException>(() => RequestAssembly.TryRead(null!, out _, out _));
    }
}
