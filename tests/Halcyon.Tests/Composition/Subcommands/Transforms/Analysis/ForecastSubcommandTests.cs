using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ForecastSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ForecastSubcommand(), args, input);

    [Fact]
    public void ItExtendsALine()
    {
        var (code, output, _) = Run(string.Join(' ', Enumerable.Range(0, 15).Select(i => 10 + (3 * i))), "--ahead", "2");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("alpha ", lines[0]);
        Assert.DoesNotContain("gamma", lines[0]);
        Assert.Equal(["+1    55", "+2    58"], lines[1..]);
    }

    [Fact]
    public void AWaveContinuesWithAPeriod()
    {
        var wave = SubcommandTestHost.Run(new SignalSubcommand(), ["--tone", "0.05", "--samples", "100"]).Out;

        var (code, output, _) = Run(wave, "--period", "20", "--ahead", "3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("gamma", output);
        Assert.Equal(4, output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void FixedFactorsAppearInTheHeader() => Assert.StartsWith("alpha 0.5, beta 0.2;", Run("1 2 4 3 5 6 8", "--alpha", "0.5", "--beta", "0.2").Out);

    [Theory]
    [InlineData("1 2")]
    [InlineData("1 2 x 4")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--ahead", "0")]
    [InlineData("--alpha", "0.001")]
    [InlineData("--period", "1")]
    [InlineData("--period", "9")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2 3 4 5 6 7 8", option, value).Code);
}
