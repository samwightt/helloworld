using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Editing;

public class LinesSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "b\na\nb\nc\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new LinesSubcommand(), args, input, files);

    [Fact]
    public void WithoutOptionsItCopiesTheLines() => Assert.Equal("b\na\nb\nc\n", Run([]).Out);

    [Fact]
    public void ItCombinesTheOperations() =>
        Assert.Equal("1  c\n2  b\n", Run(["--unique", "--sort", "--reverse", "--take", "2", "--number"]).Out);

    [Fact]
    public void ItReadsAFile() => Assert.Equal("x\n", Run(["f.txt"], files: new() { ["f.txt"] = "x" }).Out);

    [Fact]
    public void ShuffleIsReproducibleWithASeed()
    {
        var input = string.Join("\n", Enumerable.Range(1, 30));

        Assert.Equal(Run(["--shuffle", "--seed", "3"], input).Out, Run(["--shuffle", "--seed", "3"], input).Out);
        Assert.NotEqual(Run(["--shuffle", "--seed", "3"], input).Out, Run(["--shuffle", "--seed", "4"], input).Out);
    }

    [Fact]
    public void ShuffleWithoutASeedStillKeepsEveryLine() =>
        Assert.Equal(["a", "b", "c"], Run(["--shuffle"], "c\na\nb").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries).Order());

    [Theory]
    [InlineData("--seed 3")]
    [InlineData("--take -1")]
    [InlineData("--take x")]
    [InlineData("--bogus")]
    [InlineData("a b")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon lines", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon lines: cannot read 'nope.txt'", error);
    }
}
