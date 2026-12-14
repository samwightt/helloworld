using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class QueueSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new QueueSubcommand(), args);

    [Fact]
    public void ItReportsTheWaitAgainstTheory()
    {
        var (code, output, _) = Run("--seed", "1", "--customers", "20000");

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("queue length: ", output);
        Assert.Contains("20000 customers, 1 server(s), arrivals 0.8/unit, service 1/unit each", output);
        Assert.Contains("(theory 4)", output);
        Assert.Contains("servers busy 8", output);
    }

    [Fact]
    public void AnOverloadedQueueSaysTheWaitIsUnbounded() => Assert.Contains("theory unbounded", Run("--arrival", "2", "--seed", "1").Out);

    [Fact]
    public void MoreServersAreReported() => Assert.Contains("3 server(s)", Run("--servers", "3", "--arrival", "2", "--seed", "1").Out);

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "5").Out, Run("--seed", "5").Out);

    [Theory]
    [InlineData("--arrival", "0")]
    [InlineData("--service", "x")]
    [InlineData("--servers", "0")]
    [InlineData("--servers", "51")]
    [InlineData("--customers", "9")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
