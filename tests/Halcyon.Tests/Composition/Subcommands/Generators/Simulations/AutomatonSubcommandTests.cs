using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class AutomatonSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new AutomatonSubcommand(), args);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItDrawsRule30ByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        var rows = Rows(output);
        Assert.Equal(30, rows.Length);
        Assert.All(rows, row => Assert.Equal(61, row.Length));
        Assert.Equal(1, rows[0].Count(character => character == '#'));
    }

    [Fact]
    public void ItDrawsASierpinskiTriangleForRule90() =>
        Assert.Equal(["   #   ", "  # #  ", " #   # ", "# # # #"], Rows(Run("--rule", "90", "--width", "7", "--generations", "4").Out));

    [Fact]
    public void ItUsesTheFillCharacter() => Assert.StartsWith("   *", Rows(Run("--width", "7", "--generations", "1", "--fill", "*").Out)[0]);

    [Fact]
    public void ARandomStartNeedsASeedToBeRepeatable()
    {
        var first = Run("--start", "random", "--seed", "4").Out;

        Assert.Equal(first, Run("--start", "RANDOM", "--seed", "4").Out);
        Assert.NotEqual(first, Run("--start", "random", "--seed", "5").Out);
    }

    [Theory]
    [InlineData("--rule", "256")]
    [InlineData("--rule", "-1")]
    [InlineData("--width", "4")]
    [InlineData("--generations", "0")]
    [InlineData("--generations", "201")]
    [InlineData("--start", "middle")]
    [InlineData("--fill", " ")]
    [InlineData("--fill", "ab")]
    [InlineData("--seed", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon automaton", error);
    }

    [Fact]
    public void ItRefusesPositionalArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run("extra").Code);
}
