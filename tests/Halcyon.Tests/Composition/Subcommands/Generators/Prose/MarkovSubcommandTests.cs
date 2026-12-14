using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class MarkovSubcommandTests
{
    private const string Corpus = "a b c a b c a b c";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new MarkovSubcommand(), args, input, files);

    [Fact]
    public void ItLearnsFromStandardInput()
    {
        var (code, output, _) = Run(["--words", "7", "--seed", "3"], Corpus);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("a b c a b c a\n", output);
    }

    [Fact]
    public void ItLearnsFromAFile() =>
        Assert.Equal("a b c a b c a\n", Run(["s.txt", "--words", "7", "--seed", "3"], files: new() { ["s.txt"] = Corpus }).Out);

    [Fact]
    public void Wrap_BreaksTheOutputIntoLines()
    {
        var lines = Run(["--words", "30", "--seed", "1", "--wrap", "10"], Corpus).Out.TrimEnd('\n').Split('\n');

        Assert.All(lines, line => Assert.True(line.Length <= 10, line));
        Assert.True(lines.Length > 1);
    }

    [Fact]
    public void Order_ChangesHowMuchContextIsUsed() =>
        Assert.Equal("a b c a b\n", Run(["--words", "5", "--order", "1", "--seed", "1"], Corpus).Out);

    [Fact]
    public void AMissingFile_Fails()
    {
        var (code, _, error) = Run(["gone.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'gone.txt'", error);
    }

    [Fact]
    public void ASampleThatIsTooShort_FailsAndSaysSo()
    {
        var (code, _, error) = Run([], "one two");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon markov: The sample needs more than 2 words to learn from.", error);
    }

    [Theory]
    [InlineData("--words 0", "--words must be between 1 and 100000.")]
    [InlineData("--order 9", "--order must be between 1 and 5.")]
    [InlineData("--wrap 2", "--wrap must be between 8 and 1000.")]
    [InlineData("--seed x", "--seed needs a whole number, not 'x'.")]
    [InlineData("a b", "Unexpected argument 'b'.")]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' '), Corpus);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon markov", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new MarkovSubcommand();

        Assert.Equal("markov", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
