using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class KnnSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new KnnSubcommand(), args, input);

    private const string Data = "0 0 a\n0 1 a\n1 0 a\n1 1 a\n9 9 b\n9 10 b\n10 9 b\n10 10 b\n";

    [Fact]
    public void ItLabelsEachQueryAndReportsAccuracy()
    {
        var (code, output, _) = Run(Data, "--at", "2,2", "--at", "8,8");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("(2, 2) -> a  (votes: a 3)", lines[0]);
        Assert.Equal("(8, 8) -> b  (votes: b 3)", lines[1]);
        Assert.Equal("leave-one-out accuracy at k=3: 100%; best k up to 15 is 1 (100%)", lines[2]);
    }

    [Fact]
    public void WithoutQueriesItStillChecksAccuracy() => Assert.StartsWith("leave-one-out accuracy", Run(Data).Out);

    [Fact]
    public void KCanBeChosen() => Assert.Contains("(votes: a 1)", Run(Data, "-k", "1", "--at", "0,0").Out);

    [Theory]
    [InlineData("1 2 a")]
    [InlineData("1 2")]
    public void BadTrainingDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("-k", "8")]
    [InlineData("-k", "0")]
    [InlineData("--at", "1")]
    [InlineData("--at", "x,y")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Data, option, value).Code);
}
