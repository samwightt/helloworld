using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class KuramotoSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new KuramotoSubcommand(), args);

    [Fact]
    public void StrongCouplingSynchronisesTheCrowd()
    {
        var (code, output, _) = Run("--coupling", "6", "--seed", "1", "--oscillators", "100", "--time", "30");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("r over time: ", output);
        Assert.Contains("critical 1.60", output);
        Assert.Matches(@"final order r = 0\.9\d", output);
    }

    [Fact]
    public void NoCouplingLeavesTheCrowdScattered() => Assert.Matches(@"final order r = 0\.[0-2]\d", Run("--coupling", "0", "--seed", "1", "--oscillators", "400").Out);

    [Fact]
    public void ThePhaseCircleHasTwelveSlices() => Assert.Equal(12, Run("--seed", "2", "--oscillators", "50").Out.Split('\n').Count(line => line.Contains("° |")));

    [Fact]
    public void ASweepRisesAcrossTheCriticalCoupling()
    {
        var lines = Run("--sweep", "--seed", "1", "--oscillators", "200", "--time", "30").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(12, lines.Length);
        Assert.StartsWith("K 0.00", lines[0]);
        Assert.Contains("critical coupling is 1.60", lines[^1]);
        Assert.True(double.Parse(lines[10].Split(' ')[^1], System.Globalization.CultureInfo.InvariantCulture) > 0.8);
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "4").Out, Run("--seed", "4").Out);

    [Theory]
    [InlineData("--oscillators", "1")]
    [InlineData("--coupling", "-1")]
    [InlineData("--spread", "x")]
    [InlineData("--time", "0")]
    [InlineData("--time", "201")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
