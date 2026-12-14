using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class AutocorrelateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new AutocorrelateSubcommand(), args, input);

    private static string Wave(params string[] extra) => SubcommandTestHost.Run(new SignalSubcommand(), ["--tone", "0.05", "--samples", "200", .. extra]).Out;

    [Fact]
    public void ItFindsThePeriodOfASignal()
    {
        var (code, output, _) = Run(Wave());

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("period: 20 samples (correlation ", output);
    }

    [Fact]
    public void ItFindsThePeriodThroughNoise() => Assert.StartsWith("period: 20 samples", Run(Wave("--noise", "0.3", "--seed", "2")).Out);

    [Fact]
    public void ChartListsEveryLagFirst()
    {
        var lines = Run(Wave(), "--max-lag", "12", "--chart").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(14, lines.Length);
        Assert.StartsWith("   0   1.000", lines[0]);
        Assert.Equal("no period found", lines[^1]);
    }

    [Fact]
    public void NoiseHasNoPeriod() => Assert.Equal("no period found" + Environment.NewLine, Run(Wave("--tone", "1", "--noise", "5", "--seed", "1"), "--max-lag", "30").Out);

    [Fact]
    public void AConstantSeriesFailsWithExitOne()
    {
        var (code, _, error) = Run("2 2 2 2 2 2");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("constant", error);
    }

    [Theory]
    [InlineData("1 2 3", new string[0])]
    [InlineData("1 2 x 4 5", new string[0])]
    [InlineData("1 2 3 4 5 6", new[] { "--max-lag", "0" })]
    [InlineData("1 2 3 4 5 6", new[] { "--max-lag", "6" })]
    [InlineData("1 2 3 4 5 6", new[] { "--max-lag", "x" })]
    public void BadInputIsRefused(string input, string[] args) => Assert.Equal(ExitCode.Of(2), Run(input, args).Code);
}
