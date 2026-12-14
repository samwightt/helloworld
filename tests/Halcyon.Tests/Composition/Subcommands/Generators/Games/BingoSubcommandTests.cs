using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class BingoSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BingoSubcommand(), args);

    [Fact]
    public void ItPrintsOneCardByDefault()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(6, output.TrimEnd().Split(Environment.NewLine).Length);
    }

    [Fact]
    public void SeveralCardsAreSeparatedByBlankLinesAndDiffer()
    {
        var cards = Run("--seed", "1", "--cards", "3").Out.TrimEnd().Split(Environment.NewLine + Environment.NewLine);

        Assert.Equal(3, cards.Length);
        Assert.Equal(3, cards.Distinct().Count());
    }

    [Fact]
    public void CallsAreListedAfterTheCards()
    {
        var output = Run("--seed", "1", "--calls", "10").Out.TrimEnd().Split(Environment.NewLine);

        Assert.Equal(10, output[^1].Split(' ').Length);
        Assert.Equal("", output[^2]);
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "9", "--calls", "5").Out, Run("--seed", "9", "--calls", "5").Out);

    [Theory]
    [InlineData("--cards", "0")]
    [InlineData("--cards", "51")]
    [InlineData("--calls", "76")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
