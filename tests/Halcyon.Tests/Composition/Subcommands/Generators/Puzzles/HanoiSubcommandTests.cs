using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class HanoiSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new HanoiSubcommand(), args);

    [Fact]
    public void ItDrawsTheStartingPositionByDefault()
    {
        var (code, output, _) = Run("--disks", "2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(" ===    |     |\n=====   |     |\n----- ----- -----\n  A     B     C\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void MovesListsTheShortestSolution()
    {
        var (code, output, _) = Run("--disks", "2", "--moves");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1: disk 1 A -> B\n2: disk 2 A -> C\n3: disk 1 B -> C\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void StepDrawsTheEndOfTheSolution()
    {
        Assert.Equal("  |     |    ===\n  |     |   =====\n----- ----- -----\n  A     B     C\n".Replace("\n", Environment.NewLine), Run("--disks", "2", "--step", "3").Out);
    }

    [Theory]
    [InlineData("--disks", "0")]
    [InlineData("--disks", "17")]
    [InlineData("--disks", "2", "--step", "4")]
    [InlineData("--moves", "--step", "1")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
