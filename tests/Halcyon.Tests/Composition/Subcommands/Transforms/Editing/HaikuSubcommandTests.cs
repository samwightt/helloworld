using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Editing;

public class HaikuSubcommandTests
{
    private const string Vocabulary = "the quiet moon rises over silent water while old cherry blossoms fall and gently drift\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Vocabulary, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new HaikuSubcommand(), args, input, files);

    [Fact]
    public void ItWritesThreeLines()
    {
        var (code, output, _) = Run(["--seed", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(3, output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void CountSeparatesPoemsWithBlankLines()
    {
        var blocks = Run(["--count", "3", "--seed", "1"]).Out.TrimEnd().Replace("\r", string.Empty).Split("\n\n");

        Assert.Equal(3, blocks.Length);
        Assert.All(blocks, block => Assert.Equal(3, block.Split('\n').Length));
    }

    [Fact]
    public void ASeedMakesItRepeatable() => Assert.Equal(Run(["--seed", "9"]).Out, Run(["--seed", "9"]).Out);

    [Fact]
    public void ItReadsAFile() => Assert.Contains("go", Run(["f.txt", "--seed", "1"], "", new() { ["f.txt"] = "go" }).Out);

    [Fact]
    public void TooLittleVocabularyFailsWithAMessage()
    {
        var (code, output, error) = Run([], "international");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(string.Empty, output);
        Assert.Contains("halcyon haiku:", error);
    }

    [Theory]
    [InlineData("--count", "0")]
    [InlineData("--count", "101")]
    [InlineData("--seed", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon haiku", error);
    }
}
