using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class LadderSubcommandTests
{
    private const string Words = "hit hot dot dog cog lot log cot\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new LadderSubcommand(), args, input, files);

    [Fact]
    public void ItPrintsTheLadderOneWordPerLine()
    {
        var (code, output, _) = Run(["--from", "hit", "--to", "cog"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["hit", "hot", "cot", "cog"], output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r')));
    }

    [Fact]
    public void InlineJoinsTheStepsWithArrows() =>
        Assert.Equal("hit -> hot -> cot -> cog" + Environment.NewLine, Run(["--from", "hit", "--to", "cog", "--inline"]).Out);

    [Fact]
    public void ItReadsTheWordListFromAFile() =>
        Assert.Equal("cat -> cot" + Environment.NewLine, Run(["--from", "cat", "--to", "cot", "--inline", "words.txt"], "", new() { ["words.txt"] = "cot\n" }).Out);

    [Fact]
    public void NoLadderIsAFailure()
    {
        var (code, output, error) = Run(["--from", "hit", "--to", "zzz"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("", output);
        Assert.Contains("no ladder", error);
    }

    [Theory]
    [InlineData("--from", "hit")]
    [InlineData("--to", "hit")]
    public void ItNeedsBothEnds(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon ladder", error);
    }

    [Fact]
    public void ItRefusesWordsOfDifferentLengths()
    {
        var (code, _, error) = Run(["--from", "hit", "--to", "hits"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("same length", error);
    }
}
