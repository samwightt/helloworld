using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ReadabilitySubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new ReadabilitySubcommand(), args, input);

    [Fact]
    public void ItReportsTheCountsAndTheScores()
    {
        var (code, output, _) = Run("The cat sat on the mat.\n");

        Assert.Equal(ExitCode.Success, code);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(5, lines.Length);
        Assert.Equal("words 6, sentences 1, syllables 6", lines[0]);
        Assert.StartsWith("reading ease 116.", lines[1]);
        Assert.EndsWith("(very easy)", lines[1]);
        Assert.StartsWith("Flesch-Kincaid grade", lines[2]);
        Assert.StartsWith("automated readability index", lines[3]);
        Assert.StartsWith("Coleman-Liau index", lines[4]);
    }

    [Fact]
    public void ItReadsAFile()
    {
        var (code, output, _) = SubcommandTestHost.Run(new ReadabilitySubcommand(), ["notes.txt"], "", new() { ["notes.txt"] = "One two three." });

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("words 3", output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 2 3")]
    public void TextWithoutWordsIsAUsageError(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run(input).Code);

    [Fact]
    public void UnknownOptionsAreUsageErrors() => Assert.Equal(SubcommandCatalog.UsageError, Run("word", "--bogus").Code);
}
