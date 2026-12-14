using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class PendulumSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PendulumSubcommand(), args);

    [Fact]
    public void ItDrawsThePathAndDescribesTheRelease()
    {
        var (code, output, _) = Run("--seconds", "5", "--height", "16", "--width", "40");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(17, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("5 s from 120° and -10°  (o path, S start)", output);
    }

    [Fact]
    public void ATwinReportsWhenItDiverged()
    {
        var output = Run("--twin", "0.01", "--seconds", "30").Out;

        Assert.Contains("x twin", output);
        Assert.Contains("a 0.01° difference grew to over 1 unit apart after", output);
    }

    [Fact]
    public void AGentleSwingsTwinStaysClose() => Assert.Contains("the twin stayed within 1 unit for all 10 s", Run("--first", "5", "--second", "5", "--seconds", "10", "--twin", "0.01").Out);

    [Fact]
    public void ItIsDeterministic() => Assert.Equal(Run("--seconds", "3").Out, Run("--seconds", "3").Out);

    [Theory]
    [InlineData("--seconds", "0")]
    [InlineData("--seconds", "700")]
    [InlineData("--first", "x")]
    [InlineData("--twin", "0")]
    [InlineData("--width", "3")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
