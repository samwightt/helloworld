using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class TerrainSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new TerrainSubcommand(), args);

    [Fact]
    public void ItDrawsADefaultSizedMap()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        var rows = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(20, rows.Length);
        Assert.All(rows, row => Assert.Equal(60, row.Length));
    }

    [Fact]
    public void ItHonoursWidthHeightScaleAndSea()
    {
        var rows = Run("--width", "30", "--height", "8", "--scale", "4", "--sea", "0", "--seed", "2").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(8, rows.Length);
        Assert.All(rows, row => Assert.Equal(30, row.Length));
        Assert.DoesNotContain(rows, row => row.Contains('~') || row.Contains('-'));
    }

    [Fact]
    public void ASeedMakesItRepeatable() => Assert.Equal(Run("--seed", "9").Out, Run("--seed", "9").Out);

    [Theory]
    [InlineData("--width", "4")]
    [InlineData("--height", "201")]
    [InlineData("--scale", "1")]
    [InlineData("--sea", "91")]
    [InlineData("--seed", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon terrain", error);
    }

    [Fact]
    public void ItRefusesPositionalArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run("extra").Code);
}
