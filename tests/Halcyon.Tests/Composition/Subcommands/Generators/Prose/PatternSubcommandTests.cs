using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class PatternSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new PatternSubcommand(), args);

    [Fact]
    public void ItWritesOneLineByDefault() =>
        Assert.Equal("id-5\n", Run("id-{int:5-5}").Out);

    [Fact]
    public void Count_WritesThatManyLines()
    {
        var lines = Run("{alpha:6}", "--count", "4", "--seed", "1").Out.TrimEnd('\n').Split('\n');

        Assert.Equal(4, lines.Length);
        Assert.All(lines, line => Assert.Matches("^[a-z]{6}$", line));
    }

    [Fact]
    public void TheSameSeed_GivesTheSameLines()
    {
        Assert.Equal(Run("{hex:8}", "--count", "3", "--seed", "5").Out, Run("{hex:8}", "--count", "3", "--seed", "5").Out);
        Assert.NotEqual(Run("{hex:8}", "--count", "3", "--seed", "5").Out, Run("{hex:8}", "--count", "3", "--seed", "6").Out);
    }

    [Fact]
    public void Unique_MakesEveryLineDifferent()
    {
        var lines = Run("{int:1-30}", "--count", "30", "--seed", "1", "--unique").Out.TrimEnd('\n').Split('\n');

        Assert.Equal(30, lines.Distinct().Count());
    }

    [Fact]
    public void Unique_FailsWhenThePatternCannotMakeEnoughDifferentLines()
    {
        var (code, output, error) = Run("{pick:a|b}", "--count", "5", "--unique", "--seed", "1");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(2, output.TrimEnd('\n').Split('\n').Length);
        Assert.Contains("cannot make 5 different lines (stopped after 2)", error);
    }

    [Theory]
    [InlineData("", "Give exactly one pattern.")]
    [InlineData("a b", "Give exactly one pattern.")]
    [InlineData("x --count 0", "--count must be between 1 and 100000.")]
    [InlineData("x --seed y", "--seed needs a whole number, not 'y'.")]
    [InlineData("{nope}", "Unknown generator '{nope}'")]
    [InlineData("x --bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon pattern", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new PatternSubcommand();

        Assert.Equal("pattern", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
