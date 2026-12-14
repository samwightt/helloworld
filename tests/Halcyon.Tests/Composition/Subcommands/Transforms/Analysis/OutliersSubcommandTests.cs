using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class OutliersSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new OutliersSubcommand(), args, input);

    private const string Series = "10 11 9 10 12 10 11 9 10 50";

    [Fact]
    public void ItListsTheOutlier()
    {
        var (code, output, _) = Run(Series);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("[9] 50  (+", lines[0]);
        Assert.Equal("1 outlier in 10 values", lines[1]);
    }

    [Fact]
    public void MadUsesDeviations() => Assert.Contains("deviations", Run(Series, "--method", "mad").Out);

    [Fact]
    public void ACleanSeriesHasNone() => Assert.Equal("no outliers in 6 values" + Environment.NewLine, Run("1 2 3 4 5 6").Out);

    [Fact]
    public void AThresholdCanBeRaised() => Assert.StartsWith("no outliers", Run(Series, "--threshold", "100").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 x 4")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--method", "grubbs")]
    [InlineData("--threshold", "0.001")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Series, option, value).Code);
}
