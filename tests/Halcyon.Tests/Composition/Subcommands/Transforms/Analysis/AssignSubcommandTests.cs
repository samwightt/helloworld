using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class AssignSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new AssignSubcommand(), args, input);

    [Fact]
    public void ItPrintsThePairingAndTotal()
    {
        var (code, output, _) = Run("4 1 3\n2 0 5\n3 2 2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(
            string.Join(Environment.NewLine, "row 1 -> column 2 (1)", "row 2 -> column 1 (2)", "row 3 -> column 3 (2)", "total cost 5") + Environment.NewLine,
            output);
    }

    [Fact]
    public void MaxReportsAGain() => Assert.EndsWith("total gain 11" + Environment.NewLine, Run("4 1 3\n2 0 5\n3 2 2", "--max").Out);

    [Fact]
    public void SpareColumnsAreListed() => Assert.Contains("unused columns: 1", Run("9 1 2\n9 2 1").Out);

    [Fact]
    public void LeftOverRowsAreUnassigned() => Assert.Contains("row 1 -> unassigned", Run("5 9\n1 9\n9 2").Out);

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n3")]
    [InlineData("a b")]
    public void BadTablesExitTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
