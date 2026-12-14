using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class PcaSubcommandTests
{
    private const string Table = "x y\n1 2\n2 4\n3 6\n4 8\n5 10\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new PcaSubcommand(), args, input);

    [Fact]
    public void ItChartsTheVarianceAndListsTheLoadings()
    {
        var (code, output, _) = Run(Table);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("PC1 | ######################################## 100", output);
        Assert.Contains("PC1:  0.447 x   0.894 y", output);
        Assert.Contains("percent of the variance", output);
    }

    [Fact]
    public void ScoresAreListedPerRow()
    {
        var lines = Run(Table, "--scores", "1").Out.TrimEnd().Split(Environment.NewLine);

        Assert.Equal(5, lines.Count(line => line.Length > 0 && (char.IsDigit(line[0]) || line[0] == '-') && !line.StartsWith("PC", StringComparison.Ordinal)));
    }

    [Fact]
    public void StandardisingChangesTheShares() => Assert.Contains("PC1 | ", Run("1 100\n2 300\n3 200\n4 500\n", "--standardise").Out);

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n")]
    [InlineData("1 2\n3 x\n")]
    public void BadTablesAreRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--scores", "3")]
    [InlineData("--scores", "-1")]
    [InlineData("--scores", "21")]
    [InlineData("--scores", "x")]
    public void BadScoreCountsAreRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(Table, args).Code);
}
