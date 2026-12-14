using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class MadlibSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "") =>
        SubcommandTestHost.Run(new MadlibSubcommand(), args, input);

    [Fact]
    public void ItFillsTheBlanksOfTheStory()
    {
        var (code, output, _) = Run(["The", "{color}", "{animal}", "--seed", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Matches("^The [a-z]+ [a-z]+\n$", output);
    }

    [Fact]
    public void Set_PinsALabelAndMayBeRepeated()
    {
        var (_, output, _) = Run(["{name:a} and {name:b} and {name:a}", "--set", "a=Ada", "--set", "b=Bo"]);

        Assert.Equal("Ada and Bo and Ada\n", output);
    }

    [Fact]
    public void CountAndSeed_WriteRepeatableStories()
    {
        var first = Run(["{noun}", "--count", "4", "--seed", "2"]).Out;

        Assert.Equal(4, first.TrimEnd('\n').Split('\n').Length);
        Assert.Equal(first, Run(["{noun}", "--count", "4", "--seed", "2"]).Out);
    }

    [Fact]
    public void Dash_ReadsTheStoryFromStandardInput() =>
        Assert.Equal("Ada!\n", Run(["-", "--set", "w=Ada"], "{name:w}!\r\n").Out);

    [Theory]
    [InlineData("", "Give the story")]
    [InlineData("{nope}", "Unknown kind of word '{nope}'")]
    [InlineData("{noun} --set", "--set needs a value.")]
    [InlineData("{noun} --set x", "--set needs label=word, not 'x'.")]
    [InlineData("{noun} --set =x", "--set needs label=word")]
    [InlineData("{noun} --set x=", "--set needs label=word")]
    [InlineData("{noun} --set zzz=x", "no blank labelled 'zzz'")]
    [InlineData("{noun} --count 0", "--count must be between 1 and 1000.")]
    [InlineData("{noun} --seed x", "--seed needs a whole number, not 'x'.")]
    [InlineData("{noun} --bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon madlib", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new MadlibSubcommand();

        Assert.Equal("madlib", command.Name);
        Assert.Contains("{noun}", command.Summary);
    }
}
