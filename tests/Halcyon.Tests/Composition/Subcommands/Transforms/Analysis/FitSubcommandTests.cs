using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class FitSubcommandTests
{
    private const string Points = "1 3.1\n2 4.9\n3 7.2\n4 8.8\n5 11.1\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new FitSubcommand(), args, input);

    [Fact]
    public void ItPrintsTheEquationAndGoodnessOfFit()
    {
        var (code, output, _) = Run(Points);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("y = 1.99x + 1.05\nR² = 0.997305, rmse = 0.146287, 5 points\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void AtPredictsAndResidualsListTheErrors()
    {
        var (_, output, _) = Run(Points, "--at", "6", "--at", "0", "--residuals");

        Assert.Contains("f(6) = 12.99", output);
        Assert.Contains("f(0) = 1.05", output);
        Assert.Contains("2 4.9 residual -0.13", output);
    }

    [Fact]
    public void PlotDrawsThePointsAndTheFittedCurve()
    {
        var (code, output, _) = Run(Points, "--plot");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("(o data, * fit)", output);
        Assert.Contains("*", output);
    }

    [Fact]
    public void DegreeAndDigitsChangeTheFit()
    {
        var (_, output, _) = Run("0 1\n1 0\n2 3\n3 10\n4 21\n", "--degree", "2", "--digits", "4");

        Assert.StartsWith("y = 2x^2 - 3x + 1" + Environment.NewLine, output);
    }

    [Theory]
    [InlineData("1 2\n", "--degree", "1")]
    [InlineData("a b\n", "--degree", "1")]
    [InlineData("1 2\n3 4\n", "--degree", "9")]
    [InlineData("1 2\n3 4\n", "--at", "soon")]
    [InlineData("1 2\n3 4\n", "--digits", "0")]
    public void BadInputIsRefused(string input, string option, string value) => Assert.Equal(ExitCode.Of(2), Run(input, option, value).Code);

    [Fact]
    public void NoPointsAreRefused() => Assert.Equal(ExitCode.Of(2), Run("# nothing\n").Code);
}
