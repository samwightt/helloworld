using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ChangepointSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ChangepointSubcommand(), args, input);

    private const string Series = "1 1.1 0.9 1 1.05 0.95 1 1.1 5 5.1 4.9 5 5.05 4.95 5 5.1";

    [Fact]
    public void ItReportsTheShift()
    {
        var (code, output, _) = Run(Series);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("0..7  mean 1.013  (8 values)", output);
        Assert.Contains("8..15  mean 5.013  (8 values)", output);
        Assert.EndsWith("1 change at 8" + Environment.NewLine, output);
    }

    [Fact]
    public void AFlatSeriesHasNoChange() => Assert.EndsWith("no change found" + Environment.NewLine, Run("2 2.1 1.9 2 2.05 1.95 2 2.1").Out);

    [Fact]
    public void ARaisedMinimumHidesShortStretches() => Assert.EndsWith("no change found" + Environment.NewLine, Run(Series, "--min-size", "9").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 x 4 5 6 7")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--min-size", "1")]
    [InlineData("--sensitivity", "0")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Series, option, value).Code);
}
