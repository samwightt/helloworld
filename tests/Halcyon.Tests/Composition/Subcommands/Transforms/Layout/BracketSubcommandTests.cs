using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class BracketSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "A\nB\nC\nD\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new BracketSubcommand(), args, input, files);

    [Fact]
    public void ItDrawsTheEntrantsInSeedOrder()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(7, output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.StartsWith("A ──┐", output);
    }

    [Fact]
    public void ItIgnoresBlankLinesAndSurroundingSpace()
    {
        var (_, output, _) = Run([], "\n  A \n\n B\n");

        Assert.Contains("A ──┐", output);
        Assert.Contains("B ──┘", output);
    }

    [Fact]
    public void ASeedShufflesRepeatably()
    {
        var names = string.Join('\n', Enumerable.Range(1, 12).Select(n => $"p{n}"));

        var first = Run(["--seed", "3"], names).Out;
        var second = Run(["--seed", "3"], names).Out;
        var plain = Run([], names).Out;

        Assert.Equal(first, second);
        Assert.NotEqual(plain, first);
    }

    [Fact]
    public void ShuffleAloneStillDrawsEveryone()
    {
        var (code, output, _) = Run(["--shuffle"]);

        Assert.Equal(ExitCode.Success, code);
        foreach (var name in new[] { "A", "B", "C", "D" })
        {
            Assert.Contains(name + " ", output);
        }
    }

    [Fact]
    public void ItReadsAFile()
    {
        var (_, output, _) = Run(["names.txt"], "", new() { ["names.txt"] = "X\nY\n" });

        Assert.Contains("X ──┐", output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("only one\n")]
    public void ItNeedsAtLeastTwoEntrants(string input)
    {
        var (code, _, error) = Run([], input);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("2 to 64 entrants", error);
    }

    [Fact]
    public void ItRefusesABadSeed()
    {
        var (code, _, error) = Run(["--seed", "x"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon bracket", error);
    }
}
