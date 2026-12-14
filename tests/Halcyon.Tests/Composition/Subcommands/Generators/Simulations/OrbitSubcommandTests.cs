using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class OrbitSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new OrbitSubcommand(), args);

    [Fact]
    public void ItDrawsTheSystemAndALegend()
    {
        var (code, output, _) = Run("--seed", "3", "--planets", "3", "--width", "60", "--height", "20");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("* star, 1 = a ", output);
        Assert.Contains("3 = a ", output);
        Assert.Equal(21, output.Split(Environment.NewLine).Length - 1);
    }

    [Fact]
    public void TheSameSeedGivesTheSamePicture() => Assert.Equal(Run("--seed", "9").Out, Run("--seed", "9").Out);

    [Fact]
    public void ADifferentSeedGivesADifferentPicture() => Assert.NotEqual(Run("--seed", "1").Out, Run("--seed", "2").Out);

    [Fact]
    public void ACircularSystemReportsZeroEccentricity() => Assert.Contains("e 0,", Run("--seed", "1", "--eccentricity", "0").Out);

    [Theory]
    [InlineData("--planets", "0")]
    [InlineData("--planets", "9")]
    [InlineData("--eccentricity", "95")]
    [InlineData("--orbits", "0")]
    [InlineData("--width", "3")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
