using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class TuringSubcommandTests
{
    private const string Increment = "inc 1 -> 1 R inc\ninc 0 -> 0 R inc\ninc _ -> _ L back\nback 1 -> 0 L back\nback 0 -> 1 S halt\nback _ -> 1 S halt\n";

    private static (ExitCode Code, string Out, string Error) Run(string rules, params string[] args) => SubcommandTestHost.Run(new TuringSubcommand(), args, rules);

    [Fact]
    public void ItRunsTheRulesFromInput()
    {
        var (code, output, error) = Run(Increment, "--tape", "1011");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1100" + Environment.NewLine, output);
        Assert.Contains("halted after 8 steps", error);
    }

    [Fact]
    public void TraceShowsEveryStep()
    {
        var (_, output, _) = Run(Increment, "--tape", "1", "--trace");

        Assert.Contains("[1]", output);
        Assert.Contains("halt", output);
    }

    [Fact]
    public void AStuckMachineFails()
    {
        var (code, _, error) = Run("a 1 -> 1 R a", "--tape", "12");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("stuck in state 'a'", error);
    }

    [Fact]
    public void TheStepLimitIsReported()
    {
        var (code, _, error) = Run("a _ -> _ R a", "--max-steps", "7");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("limit of 7 steps", error);
    }

    [Fact]
    public void BadRulesFail()
    {
        var (code, _, error) = Run("nonsense");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("Line 1", error);
    }

    [Fact]
    public void ABadLimitIsRefused() => Assert.Equal(ExitCode.Of(2), Run(Increment, "--max-steps", "-3").Code);
}
