using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class LoremSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new LoremSubcommand(), args);

    [Fact]
    public void ByDefault_WritesOneParagraph()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(LoremIpsum.Paragraphs(1, 1) + "\n", output);
    }

    [Theory]
    [InlineData("--words", "5")]
    [InlineData("--sentences", "2")]
    [InlineData("--paragraphs", "3")]
    public void TheSameSeed_GivesTheSameText(string unit, string count)
    {
        Assert.Equal(Run(unit, count, "--seed", "9").Out, Run(unit, count, "--seed", "9").Out);
        Assert.NotEqual(Run(unit, count, "--seed", "9").Out, Run(unit, count, "--seed", "10").Out);
    }

    [Fact]
    public void Words_GivesTheRequestedCount() =>
        Assert.Equal(12, Run("--words", "12").Out.Trim().Split(' ').Length);

    [Fact]
    public void Wrap_KeepsLinesWithinTheWidth()
    {
        var lines = Run("--paragraphs", "2", "--seed", "3", "--wrap", "30").Out.Split('\n');

        Assert.All(lines, line => Assert.True(line.Length <= 30, line));
        Assert.Contains("", lines);
    }

    [Fact]
    public void Case_RewritesTheText()
    {
        var (code, output, _) = Run("--words", "4", "--seed", "2", "--case", "upper");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(LoremIpsum.Words(4, 2).ToUpperInvariant() + "\n", output);
    }

    [Theory]
    [InlineData(new[] { "--words", "1", "--sentences", "1" }, "Choose one of --words, --sentences or --paragraphs.")]
    [InlineData(new[] { "--words", "0" }, "--words must be between 1 and 10000.")]
    [InlineData(new[] { "--wrap", "3" }, "--wrap must be between 8 and 1000.")]
    [InlineData(new[] { "--seed", "x" }, "--seed needs a whole number, not 'x'.")]
    [InlineData(new[] { "--case", "nope" }, "Unknown case 'nope'.")]
    [InlineData(new[] { "stray" }, "Unexpected argument 'stray'.")]
    [InlineData(new[] { "--bogus" }, "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string[] args, string problem)
    {
        var (code, output, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon lorem", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new LoremSubcommand();

        Assert.Equal("lorem", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
