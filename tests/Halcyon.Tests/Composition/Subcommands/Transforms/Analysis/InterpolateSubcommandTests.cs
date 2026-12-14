using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class InterpolateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new InterpolateSubcommand(), args, input);

    private const string Points = "0 0\n10 100\n20 100";

    [Fact]
    public void AtPrintsTheEstimate()
    {
        var (code, output, _) = Run(Points, "--method", "linear", "--at", "2.5", "--at", "15");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("2.5 25" + Environment.NewLine + "15 100" + Environment.NewLine, output);
    }

    [Fact]
    public void WithoutAtItSamplesTheWholeRange()
    {
        var lines = Run(Points, "--method", "linear", "--samples", "5").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["0 0", "5 50", "10 100", "15 100", "20 100"], lines);
    }

    [Fact]
    public void PlotDrawsTheCurve() => Assert.Contains('*', Run(Points, "--plot", "--samples", "2").Out);

    [Fact]
    public void ASplineIsTheDefault() => Assert.NotEqual(Run(Points, "--at", "5").Out, Run(Points, "--method", "linear", "--at", "5").Out);

    [Theory]
    [InlineData("--at", "30")]
    [InlineData("--at", "x")]
    [InlineData("--method", "magic")]
    [InlineData("--samples", "1")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Points, option, value).Code);

    [Theory]
    [InlineData("1 2")]
    [InlineData("1 2\n1 3")]
    [InlineData("a b\nc d")]
    public void BadPointsExitTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
