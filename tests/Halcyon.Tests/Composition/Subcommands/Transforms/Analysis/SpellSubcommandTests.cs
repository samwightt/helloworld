using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SpellSubcommandTests
{
    private static Dictionary<string, string> Files(string? text = null) => new() { ["dict.txt"] = "the\ncat\nsat\non\nmat\n", ["essay.txt"] = text ?? "the cat sat\non teh mat\n" };

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new SpellSubcommand(), args, input, files ?? Files());

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItReportsUnknownWordsWithPositionAndSuggestions()
    {
        var (code, output, _) = Run(["--dict", "dict.txt", "essay.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(["2:4: teh -> the"], Lines(output));
    }

    [Fact]
    public void ItReadsStandardInputWhenNoFileIsGiven()
    {
        var (_, output, _) = Run(["--dict", "dict.txt"], "the cat zzzz\n");

        Assert.Equal(["1:9: zzzz"], Lines(output));
    }

    [Fact]
    public void CorrectTextSucceedsQuietly()
    {
        var (code, output, _) = Run(["--dict", "dict.txt"], "The cat sat on the mat.");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("", output);
    }

    [Fact]
    public void WordsOnlyListsEachUnknownWordOnce() =>
        Assert.Equal(["teh", "xyz"], Lines(Run(["--dict", "dict.txt", "--words-only"], "teh xyz teh").Out));

    [Fact]
    public void SuggestionsCanBeTurnedOff() => Assert.Equal(["1:1: teh"], Lines(Run(["--dict", "dict.txt", "--suggestions", "0"], "teh").Out));

    [Fact]
    public void AMissingDictionaryFileFails()
    {
        var (code, _, error) = Run(["--dict", "nope.txt"], "text");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("nope.txt", error);
    }

    [Fact]
    public void AnEmptyDictionaryFails()
    {
        var (code, _, error) = Run(["--dict", "empty.txt"], "text", new() { ["empty.txt"] = "\n" });

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no words", error);
    }

    [Theory]
    [InlineData]
    [InlineData("--dict", "dict.txt", "--suggestions", "11")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon spell", error);
    }
}
