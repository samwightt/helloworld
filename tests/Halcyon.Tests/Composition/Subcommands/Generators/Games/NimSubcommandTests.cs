using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class NimSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new NimSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItFindsTheWinningMove() =>
        Assert.Equal(
            ["heaps 3 4 5", "nim-sum 2", "the player to move wins with perfect play; winning moves:", "  take 2 from heap 1 (3 -> 1)"],
            Lines(Run("3", "4", "5").Out));

    [Fact]
    public void ABalancedPositionIsLost() =>
        Assert.Equal(["heaps 1 2 3", "nim-sum 0", "the player to move loses with perfect play"], Lines(Run("1", "2", "3").Out));

    [Fact]
    public void MisereChangesTheEndgame()
    {
        var output = Run("1", "1", "--misere").Out;

        Assert.Contains("misère", output);
        Assert.Contains("take 1 from heap 1 (1 -> 0)", output);
    }

    [Fact]
    public void AnEmptyMisereGameIsAlreadyWon() => Assert.Contains("none: the game is already over", Run("0", "--misere").Out);

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("1000000001")]
    [InlineData("-1")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void TooManyHeapsAreAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(Enumerable.Repeat("1", 21).ToArray()).Code);
}
