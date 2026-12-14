using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class PairwiseSubcommandTests
{
    private const string Data = "1 2 3 2 1.5\n1.2 2.1 2.9 2.2 1.7\n9 10 11 10 9.5";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new PairwiseSubcommand(), args, input);

    [Fact]
    public void ItListsEveryPairAndFlagsTheDifferentOnes()
    {
        var (code, output, _) = Run(Data);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("1 vs 2", lines[1]);
        Assert.DoesNotContain("differ", lines[1]);
        Assert.EndsWith("differ", lines[2]);
        Assert.EndsWith("differ", lines[3]);
        Assert.Contains("2 of 3 pairs differ at 0.05", lines[^1]);
    }

    [Fact]
    public void AMethodCanBeChosen() => Assert.Equal(ExitCode.Success, Run(Data, "--method", "bonferroni").Code);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2\n3")]
    [InlineData("2 2\n3 3")]
    [InlineData("a b\nc d")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--method", "x")]
    [InlineData("--alpha", "0.9")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Data, option, value).Code);
}
