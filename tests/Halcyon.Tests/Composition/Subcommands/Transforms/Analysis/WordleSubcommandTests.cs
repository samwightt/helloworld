using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class WordleSubcommandTests
{
    private const string Words = "slate crane stale steal least\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new WordleSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItListsTheWordsThatFitTheClues()
    {
        var (code, output, _) = Run(["--guess", "crane=bbgbg"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["slate", "stale"], Lines(output));
    }

    [Fact]
    public void SeveralGuessesNarrowItFurther() =>
        Assert.Equal(["stale"], Lines(Run(["--guess", "crane=bbgbg", "--guess", "SLATE=GYGYG"]).Out));

    [Fact]
    public void SuggestNamesTheBestNextGuess()
    {
        var lines = Lines(Run(["--guess", "crane=bbgbg", "--suggest"]).Out);

        Assert.Equal("best guess: slate", lines[0]);
        Assert.Equal(3, lines.Length);
    }

    [Fact]
    public void TopLimitsTheList()
    {
        var lines = Lines(Run(["--top", "1", "--guess", "crane=bbgbg"]).Out);

        Assert.Equal(["slate", "... and 1 more"], lines);
    }

    [Fact]
    public void ScoreActsAsTheReferee()
    {
        var (code, output, _) = Run(["--score", "crane", "--answer", "slate"], "");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("bbgbg" + Environment.NewLine, output);
    }

    [Fact]
    public void NoPossibleWordIsAFailure() => Assert.Equal(ExitCode.Failure, Run(["--guess", "crane=ggggg", "--guess", "slate=ggggg"]).Code);

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal(["crane"], Lines(Run(["words.txt", "--guess", "crane=ggggg"], "", new() { ["words.txt"] = "crane\nslate\n" }).Out));

    [Theory]
    [InlineData("--guess", "crane")]
    [InlineData("--guess", "crane=ggg")]
    [InlineData("--guess", "crane=ggggx")]
    [InlineData("--score", "crane")]
    [InlineData("--answer", "slate")]
    [InlineData("--score", "crane", "--answer", "sla")]
    [InlineData("--score", "crane", "--answer", "slate", "--guess", "crane=ggggg")]
    [InlineData("--top", "0")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon wordle", error);
    }
}
