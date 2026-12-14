using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class LogisticSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new LogisticSubcommand(), args);

    [Fact]
    public void ItDrawsTheDiagramWithACaption()
    {
        var (code, output, _) = Run("--width", "40", "--height", "12");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(13, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("r from 2.5 to 4", output);
    }

    [Fact]
    public void TheRangeCanBeZoomed() => Assert.NotEqual(Run().Out, Run("--from", "3.4", "--to", "3.6").Out);

    [Theory]
    [InlineData("2.5", "period 1")]
    [InlineData("3.2", "period 2")]
    [InlineData("3.83", "period 3")]
    [InlineData("3.9", "no short cycle")]
    public void RateReportsThePeriod(string rate, string expected) => Assert.Contains(expected, Run("--rate", rate).Out);

    [Theory]
    [InlineData("--rate", "5")]
    [InlineData("--rate", "x")]
    [InlineData("--from", "3", "--to", "2")]
    [InlineData("--from", "-1")]
    [InlineData("--width", "2")]
    [InlineData("--record", "0")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
