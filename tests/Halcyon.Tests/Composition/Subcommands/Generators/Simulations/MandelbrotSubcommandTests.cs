using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class MandelbrotSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new MandelbrotSubcommand(), args);

    [Fact]
    public void ItDrawsTheDefaultView()
    {
        var (code, output, _) = Run();
        var rows = output.TrimEnd('\n').Split('\n');

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(24, rows.Length);
        Assert.Contains(rows, row => row.Contains('@'));
    }

    [Fact]
    public void ItHonoursSizeCentreZoomAndIterations()
    {
        var (code, output, _) = Run("--width", "20", "--height", "8", "--real", "-0.1", "--imaginary", "0", "--zoom", "100", "--iterations", "50");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(8, output.TrimEnd('\n').Split('\n').Length);
        Assert.All(output.TrimEnd('\n').Split('\n'), row => Assert.Equal(new string('@', 20), row));
    }

    [Fact]
    public void NegativeCentresAreRead() => Assert.Equal(ExitCode.Success, Run("--real", "-0.75", "--imaginary", "0.1").Code);

    [Theory]
    [InlineData("--width 3")]
    [InlineData("--height 301")]
    [InlineData("--real x")]
    [InlineData("--real 11")]
    [InlineData("--imaginary NaN")]
    [InlineData("--zoom 0")]
    [InlineData("--zoom 1e13")]
    [InlineData("--iterations 0")]
    [InlineData("extra")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon mandelbrot", error);
    }
}
