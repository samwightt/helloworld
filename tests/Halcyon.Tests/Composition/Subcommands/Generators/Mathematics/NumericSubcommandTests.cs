using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class NumericSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new NumericSubcommand(), args);

    [Fact]
    public void RootListsEveryRoot() =>
        Assert.Equal("x = -1.414213562\nx = 1.414213562\n".Replace("\n", Environment.NewLine), Run("root", "x^2 - 2").Out);

    [Fact]
    public void RootWithNoSignChangeExitsOne()
    {
        var (code, _, error) = Run("root", "x^2 + 1");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("no sign change", error);
    }

    [Fact]
    public void IntegralAcceptsExpressionLimitsAndDigits()
    {
        Assert.Equal("2" + Environment.NewLine, Run("integral", "sin(x)", "--from", "0", "--to", "pi").Out);
        Assert.Equal("1.77" + Environment.NewLine, Run("integral", "exp(-x^2)", "--from", "-6", "--to", "6", "--digits", "3").Out);
    }

    [Fact]
    public void DerivativeNeedsAndUsesAt() => Assert.Equal("12" + Environment.NewLine, Run("derivative", "x^3", "--at", "2").Out);

    [Fact]
    public void MinAndMaxReportThePositionAndValue()
    {
        Assert.StartsWith("x = 2.0000000", Run("min", "x^2 - 4*x", "--from", "0", "--to", "5").Out);
        Assert.EndsWith("f(x) = 1" + Environment.NewLine, Run("max", "sin(x)", "--from", "0", "--to", "3").Out);
    }

    [Theory]
    [InlineData("root")]
    [InlineData("flip", "x")]
    [InlineData("derivative", "x^2")]
    [InlineData("root", "x", "--at", "1")]
    [InlineData("root", "x", "--from", "oops")]
    [InlineData("root", "x", "--digits", "0")]
    [InlineData("root", "x", "x")]
    public void BadInputIsRefused(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void ABrokenFunctionOrRangeIsRefused()
    {
        Assert.Equal(ExitCode.Of(2), Run("root", "x +").Code);
        Assert.Equal(ExitCode.Of(2), Run("integral", "x", "--from", "3", "--to", "1").Code);
        Assert.Equal(ExitCode.Of(2), Run("integral", "1/x", "--from", "-1", "--to", "1").Code);
    }
}
