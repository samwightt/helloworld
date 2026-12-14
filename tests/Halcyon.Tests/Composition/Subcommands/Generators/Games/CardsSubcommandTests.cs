using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class CardsSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CardsSubcommand(), args);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItDealsOneFiveCardHandByDefault()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Single(Lines(output));
        Assert.Equal(5, Lines(output)[0].Split(' ').Length);
    }

    [Fact]
    public void ASeedRepeatsTheDeal() => Assert.Equal(Run("--seed", "9", "--hands", "3").Out, Run("--seed", "9", "--hands", "3").Out);

    [Fact]
    public void HandsAndSizeShapeTheDeal()
    {
        var lines = Lines(Run("--seed", "2", "--hands", "4", "--size", "3", "--ascii").Out);

        Assert.Equal(4, lines.Length);
        Assert.All(lines, line => Assert.Equal(3, line.Split(' ').Length));
        Assert.Equal(12, lines.SelectMany(line => line.Split(' ')).Distinct().Count());
    }

    [Fact]
    public void PokerNamesEachHand()
    {
        var lines = Lines(Run("--seed", "4", "--hands", "3", "--poker", "--ascii").Out);

        Assert.All(lines, line => Assert.Contains("  ", line));
    }

    [Fact]
    public void SymbolsAreTheDefaultAndAsciiSwitchesThemOff()
    {
        Assert.Matches("[♠♥♦♣]", Run("--seed", "1").Out);
        Assert.DoesNotMatch("[♠♥♦♣]", Run("--seed", "1", "--ascii").Out);
    }

    [Theory]
    [InlineData("--hands", "0")]
    [InlineData("--hands", "11", "--size", "5")]
    [InlineData("--size", "6", "--poker")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon cards", error);
    }
}
