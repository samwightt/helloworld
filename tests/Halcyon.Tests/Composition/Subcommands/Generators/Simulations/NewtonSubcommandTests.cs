using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class NewtonSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new NewtonSubcommand(), args);

    [Fact]
    public void ItDrawsTheBasinsAndALegend()
    {
        var (code, output, _) = Run("--width", "40", "--height", "12");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("z^3 - 1: o = 1+0i (", output);
        Assert.Contains("+ = -0.5+0.866i (", output);
        Assert.Contains("x = -0.5-0.866i (", output);
        Assert.Equal(13, output.TrimEnd().Split(Environment.NewLine).Length);
    }

    [Fact]
    public void TheDegreeChangesTheNumberOfRoots() => Assert.Contains("& = ", Run("--degree", "8", "--width", "30", "--height", "10").Out);

    [Fact]
    public void ZoomingOnARootFillsThePictureWithIt()
    {
        var output = Run("--real", "1", "--zoom", "100", "--width", "10", "--height", "5").Out;

        Assert.Contains("ooooooooo", output);
        Assert.Contains("(100%)", output);
    }

    [Theory]
    [InlineData("--degree", "1")]
    [InlineData("--degree", "9")]
    [InlineData("--relaxation", "0")]
    [InlineData("--zoom", "x")]
    [InlineData("--width", "3")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
