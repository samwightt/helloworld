using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class SignalSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SignalSubcommand(), args);

    [Fact]
    public void ItPrintsOneSampleOnEachLine()
    {
        var (code, output, _) = Run("--tone", "1", "--shape", "square", "--samples", "4", "--rate", "4");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["1", "1", "-1", "-1"], output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void DigitsRoundTheSamples() => Assert.Equal("0.707", Run("--tone", "1", "--samples", "2", "--rate", "8", "--digits", "3").Out.Split(Environment.NewLine)[1]);

    [Fact]
    public void ItsOutputFeedsTheSpectrumSubcommand()
    {
        var signal = Run("--tone", "5:3", "--tone", "12:1.5", "--offset", "0.5", "--samples", "64", "--rate", "64", "--digits", "10").Out;

        var spectrum = SubcommandTestHost.Run(new SpectrumSubcommand(), ["--rate", "64", "--window", "none"], signal).Out;

        Assert.Contains("5 Hz  amplitude 3", spectrum);
        Assert.Contains("12 Hz  amplitude 1.5", spectrum);
        Assert.Contains("0 Hz  amplitude 0.5", spectrum);
    }

    [Fact]
    public void NoiseFollowsTheSeed()
    {
        Assert.Equal(Run("--tone", "1", "--noise", "0.3", "--seed", "2").Out, Run("--tone", "1", "--noise", "0.3", "--seed", "2").Out);
        Assert.NotEqual(Run("--tone", "1", "--noise", "0.3", "--seed", "2").Out, Run("--tone", "1", "--noise", "0.3", "--seed", "3").Out);
    }

    [Fact]
    public void NoToneIsRefused() => Assert.Equal(ExitCode.Of(2), Run().Code);

    [Theory]
    [InlineData("--tone", "x")]
    [InlineData("--tone", "1", "--shape", "blob")]
    [InlineData("--tone", "1", "--samples", "0")]
    [InlineData("--tone", "1", "--rate", "0")]
    [InlineData("--tone", "1", "--noise", "-1")]
    [InlineData("--tone", "1", "extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
