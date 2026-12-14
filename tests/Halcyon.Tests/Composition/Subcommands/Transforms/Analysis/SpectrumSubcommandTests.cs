using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SpectrumSubcommandTests
{
    private static readonly string Signal = string.Join(' ', Enumerable.Range(0, 64).Select(t => (3 * Math.Sin(2 * Math.PI * 5 * t / 64) + 0.5).ToString("0.######", System.Globalization.CultureInfo.InvariantCulture)));

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new SpectrumSubcommand(), args, input);

    [Fact]
    public void ItListsThePeaks()
    {
        var (code, output, _) = Run(Signal, "--rate", "64");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("64 samples at 64 Hz, resolution 1 Hz", output);
        Assert.Contains("5 Hz  amplitude 3  phase -1.57", output);
        Assert.Contains("0 Hz  amplitude 0.5", output);
    }

    [Fact]
    public void TopLimitsThePeaks() => Assert.Equal(2, Run(Signal, "--rate", "64", "--top", "1", "--window", "none").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);

    [Fact]
    public void ChartDrawsBars()
    {
        var output = Run(Signal, "--rate", "64", "--chart").Out;

        Assert.Contains("5 Hz |" + new string('#', 40) + " 3", output);
    }

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 3 four")]
    [InlineData("")]
    public void BadSignalsAreRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--rate", "0")]
    [InlineData("--top", "0")]
    [InlineData("--window", "triangle")]
    public void BadOptionsAreRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run("1 2 3 4 5 6", args).Code);
}
