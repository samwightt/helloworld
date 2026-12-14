using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class SandpileSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SandpileSubcommand(), args);

    [Fact]
    public void ItDrawsASquarePatternByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(32, output.Split('\n').Length);
    }

    [Fact]
    public void SizeGrainsAndGlyphsShapeTheDrawing()
    {
        var (_, output, _) = Run("--size", "3", "--grains", "4", "--glyphs", "_abc");

        Assert.Equal(["_a_", "a_a", "_a_"], output.TrimEnd().Split('\n').Select(l => l.TrimEnd('\r')).ToArray());
    }

    [Theory]
    [InlineData("--size", "4")]
    [InlineData("--size", "200")]
    [InlineData("--grains", "-1")]
    [InlineData("--glyphs", "ab")]
    [InlineData("extra")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon sandpile", error);
    }
}
