using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class OdeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new OdeSubcommand(), args);

    [Fact]
    public void ItSolvesTheExponentialWithRungeKuttaByDefault()
    {
        var (code, output, _) = Run("y");

        Assert.Equal(ExitCode.Success, code);
        var rows = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(21, rows.Length);
        Assert.Equal("0 1", rows[0]);
        Assert.Equal("1 2.7182818", rows[^1]);
    }

    [Fact]
    public void MethodStepsAndDigitsChangeTheAnswer()
    {
        Assert.EndsWith("1 2.5937425" + Environment.NewLine, Run("y", "--method", "euler", "--steps", "10").Out);
        Assert.EndsWith("1 2.72" + Environment.NewLine, Run("y", "--digits", "3").Out);
    }

    [Fact]
    public void ShortSolutionsAreShownInFullAndAllForcesEveryStep()
    {
        Assert.Equal(11, Run("y", "--steps", "10").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Equal(101, Run("y", "--all").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void LimitsMayBeExpressions()
    {
        var rows = Run("0", "--to", "pi", "--steps", "4").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.StartsWith("3.1415927 ", rows[^1]);
    }

    [Fact]
    public void PlotDrawsTheSolution()
    {
        var (_, output, _) = Run("y", "--plot");

        Assert.Contains("(o data)", output);
        Assert.Contains("o", output);
    }

    [Fact]
    public void ABlowUpExitsOne()
    {
        var (code, _, error) = Run("y^2", "--to", "2");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("cannot continue", error);
    }

    [Theory]
    [InlineData("y +")]
    [InlineData("y", "--method", "midpoint")]
    [InlineData("y", "--steps", "0")]
    [InlineData("y", "--from", "oops")]
    [InlineData("y", "--from", "1", "--to", "1")]
    [InlineData("y", "x")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);

    [Fact]
    public void NoEquationIsRefused() => Assert.Equal(ExitCode.Of(2), Run().Code);
}
