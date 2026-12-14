using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class PlotSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PlotSubcommand(), args);

    [Fact]
    public void ItPlotsAFunctionWithALegendAndRanges()
    {
        var (code, output, _) = Run("x", "--from", "0", "--to", "10", "--ymin", "0", "--ymax", "10", "--width", "11", "--height", "11");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("x from 0 to 10, y from 0 to 10", output);
        Assert.Contains("* x", output);
        Assert.Contains("*", output.Split(Environment.NewLine)[0]);
    }

    [Fact]
    public void SeveralFunctionsGetDifferentMarks()
    {
        var (_, output, _) = Run("sin(x)", "cos(x)");

        Assert.Contains("* sin(x)", output);
        Assert.Contains("o cos(x)", output);
    }

    [Theory]
    [InlineData("--from", "left")]
    [InlineData("--ymax", "high")]
    [InlineData("--width", "3")]
    public void BadOptionsAreRefused(string option, string value)
    {
        var (code, _, error) = Run("x", option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void NoFunctionsOrTooManyAreRefused()
    {
        Assert.Equal(ExitCode.Of(2), Run().Code);
        Assert.Equal(ExitCode.Of(2), Run("x", "x", "x", "x", "x", "x").Code);
    }

    [Fact]
    public void ABadExpressionOrRangeIsRefused()
    {
        Assert.Equal(ExitCode.Of(2), Run("sqrt(x)", "--from", "-4", "--to", "-1").Code);
        Assert.Equal(ExitCode.Of(2), Run("x", "--from", "5", "--to", "1").Code);
        Assert.Equal(ExitCode.Of(2), Run("x +").Code);
    }
}
