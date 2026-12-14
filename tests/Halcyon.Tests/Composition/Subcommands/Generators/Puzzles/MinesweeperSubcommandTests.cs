using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class MinesweeperSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new MinesweeperSubcommand(), args);

    [Fact]
    public void ItShowsANineByNineOpeningByDefault()
    {
        var (code, output, _) = Run("--seed", "2");

        Assert.Equal(ExitCode.Success, code);
        var rows = output.TrimEnd().Split(Environment.NewLine);
        Assert.Equal(9, rows.Length);
        Assert.All(rows, row => Assert.Equal(9, row.Length));
        Assert.Contains('#', output);
    }

    [Fact]
    public void RevealShowsTheMines()
    {
        var output = Run("--seed", "2", "--reveal").Out;

        Assert.Equal(10, output.Count(c => c == '*'));
        Assert.DoesNotContain('#', output);
    }

    [Fact]
    public void SizeAndMinesCanBeChosen()
    {
        var rows = Run("--width", "5", "--height", "4", "--mines", "3", "--seed", "1", "--reveal").Out.TrimEnd().Split(Environment.NewLine);

        Assert.Equal(4, rows.Length);
        Assert.Equal(3, string.Concat(rows).Count(c => c == '*'));
    }

    [Theory]
    [InlineData("--width", "2")]
    [InlineData("--mines", "0")]
    [InlineData("--width", "3", "--height", "3", "--mines", "9")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
