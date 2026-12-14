using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class LpSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input) => SubcommandTestHost.Run(new LpSubcommand(), [], input);

    [Fact]
    public void ItPrintsTheOptimumAndTheVariables()
    {
        var (code, output, _) = Run("max 3 2\n1 1 <= 4\n1 3 <= 6");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(string.Join(Environment.NewLine, "maximum 12", "x1 = 4", "x2 = 0") + Environment.NewLine, output);
    }

    [Fact]
    public void MinimisingSaysMinimum() => Assert.StartsWith("minimum 9", Run("min 2 3\n1 1 >= 4\n1 3 >= 6").Out);

    [Fact]
    public void InfeasibleExitsOne()
    {
        var (code, _, error) = Run("max 1\n1 <= 2\n1 >= 5");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("infeasible", error);
    }

    [Fact]
    public void UnboundedExitsOne()
    {
        var (code, _, error) = Run("max 1 1\n1 -1 <= 3");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("larger without limit", error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("max 1 2\n1 <= 3")]
    [InlineData("max 1 two")]
    public void MalformedProgramsExitTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
