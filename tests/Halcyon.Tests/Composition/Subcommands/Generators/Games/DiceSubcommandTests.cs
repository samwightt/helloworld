using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class DiceSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new DiceSubcommand(), args);

    [Fact]
    public void ItPrintsATotalPerExpression()
    {
        var (code, output, _) = Run("2d6", "1d4+10", "--seed", "1");
        var totals = output.TrimEnd().Split('\n').Select(int.Parse).ToArray();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(2, totals.Length);
        Assert.InRange(totals[0], 2, 12);
        Assert.InRange(totals[1], 11, 14);
    }

    [Fact]
    public void VerboseShowsTheDice()
    {
        var line = Run("4d6k3", "--seed", "2", "--verbose").Out.TrimEnd();

        Assert.Matches(@"^4d6k3: \[\d, \d, \d, ~?\d\] = \d+$".Replace(@"~?\d\]", @"\d\]"), line.Replace("~", ""));
        Assert.Contains('~', line);
    }

    [Fact]
    public void CountRollsEveryExpressionThatManyTimesReproducibly()
    {
        var first = Run("d20", "d6", "--count", "3", "--seed", "5").Out;

        Assert.Equal(6, first.TrimEnd().Split('\n').Length);
        Assert.Equal(first, Run("d20", "d6", "--count", "3", "--seed", "5").Out);
    }

    [Theory]
    [InlineData("")]
    [InlineData("2d6x")]
    [InlineData("d6 --count 0")]
    [InlineData("d6 --count x")]
    [InlineData("d6 --seed x")]
    [InlineData("d6 --bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon dice", error);
    }

    [Fact]
    public void ABadExpressionIsNamedInTheMessage() =>
        Assert.Contains("'1d1': A die has between 2 and 1000 sides, not 1.", Run("1d1").Error);
}
