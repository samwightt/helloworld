using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class LifeFateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new LifeFateSubcommand(), args, input);

    [Theory]
    [InlineData(".....\n.###.\n.....\n.....\n.....\n", "repeats every 2 generations from generation 0 (3 cells)")]
    [InlineData(".....\n.##..\n.##..\n.....\n.....\n", "still life from generation 0 (4 cells)")]
    [InlineData(".....\n..#..\n.....\n.....\n.....\n", "extinct: everything is dead by generation 1")]
    public void ItReportsTheFate(string pattern, string expected)
    {
        var (code, output, _) = Run(pattern);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Fact]
    public void ALowLimitIsUndecidedAndFails()
    {
        var (code, output, _) = Run(".#...\n..#..\n###..\n.....\n.....\n", "--limit", "5");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("undecided after 5 generations", output);
    }

    [Fact]
    public void AnEmptyPatternIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run("").Code);

    [Fact]
    public void ABadLimitIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(".....\n.....\n.....\n", "--limit", "-1").Code);
}
