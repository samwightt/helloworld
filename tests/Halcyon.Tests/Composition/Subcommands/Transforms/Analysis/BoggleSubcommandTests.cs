using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class BoggleSubcommandTests
{
    private const string Words = "cat dog cow tag sun\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new BoggleSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n').Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItShowsTheBoardThenTheWordsFound()
    {
        var (code, output, _) = Run(["--board", "catdogsun"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["C A T", "D O G", "S U N", "", "cat", "dog", "sun", "tag", ""], Lines(output));
    }

    [Fact]
    public void WordsOnlyHidesTheBoard() =>
        Assert.Equal(["cat", "dog", "sun", "tag", ""], Lines(Run(["--board", "catdogsun", "--words-only"]).Out));

    [Fact]
    public void MinLengthDropsShortWords() =>
        Assert.Equal(["cats", ""], Lines(Run(["--board", "catxxsxxx", "--words-only", "--min-length", "4"], "cat cats cow").Out));

    [Fact]
    public void ARandomBoardIsRepeatableWithASeed()
    {
        var first = Run(["--seed", "4", "--size", "3"]).Out;

        Assert.Equal(first, Run(["--seed", "4", "--size", "3"]).Out);
        Assert.Equal(3, Lines(first).Take(3).Count(line => line.Split(' ').Length == 3));
    }

    [Fact]
    public void ItReadsTheWordListFromAFile() =>
        Assert.Contains("cat", Run(["words.txt", "--board", "catdogsun", "--words-only"], "", new() { ["words.txt"] = "cat\n" }).Out);

    [Fact]
    public void ABadBoardFails()
    {
        var (code, _, error) = Run(["--board", "abc"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("square number", error);
    }

    [Fact]
    public void AnEmptyWordListCannotMakeARandomBoard()
    {
        var (code, _, error) = Run([], "");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no letters", error);
    }

    [Theory]
    [InlineData("--size", "1")]
    [InlineData("--min-length", "0")]
    [InlineData("--board", "abcd", "--size", "3")]
    public void ItRefusesBadOptions(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon boggle", error);
    }
}
