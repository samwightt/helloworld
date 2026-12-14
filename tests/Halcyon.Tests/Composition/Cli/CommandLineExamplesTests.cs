using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class CommandLineExamplesTests
{
    private static string? Information(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, _ => null, text => text);

    public static TheoryData<int> ExampleNumbers()
    {
        var data = new TheoryData<int>();
        for (var i = 0; i < CommandLineHelp.Examples.Count; i++)
        {
            data.Add(i);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ExampleNumbers))]
    public void EveryExample_IsAValidCommandLine(int number)
    {
        var (description, args) = CommandLineHelp.Examples[number];

        var problem = CommandLine.Parse(args).Match<string?>(_ => null, problem => problem, _ => "informs");

        Assert.True(problem is null, $"{description}: {problem}");
    }

    [Fact]
    public void Examples_ArePrintedAsCommentsAndCommands()
    {
        var lines = CommandLineHelp.ExamplesText.Split(Environment.NewLine);

        Assert.Equal(CommandLineHelp.Examples.Count * 2, lines.Length);
        Assert.Equal("# Greet two people, each on a numbered line", lines[0]);
        Assert.Equal("halcyon --name Ada,Grace --group each --number dot", lines[1]);
        Assert.All(lines.Where((_, index) => index % 2 == 1), line => Assert.StartsWith("halcyon --", line));
    }

    [Fact]
    public void Examples_QuoteArgumentsThatNeedIt() =>
        Assert.Contains("--conjunction \"&\"", CommandLineHelp.ExamplesText);

    [Fact]
    public void WithExamples_ShowsThemWhateverElseIsGiven() =>
        Assert.Equal(CommandLineHelp.ExamplesText, Information("--style", "loud", "--examples"));

    [Fact]
    public void WithHelpAndExamples_HelpWins() =>
        Assert.Equal(CommandLineHelp.HelpText, Information("--examples", "--help"));

    [Fact]
    public void WithExamplesAndVersion_ExamplesWin() =>
        Assert.Equal(CommandLineHelp.ExamplesText, Information("--version", "--examples"));

    [Fact]
    public void HelpText_MentionsExamples() =>
        Assert.Contains("--examples", CommandLineHelp.HelpText);
}
