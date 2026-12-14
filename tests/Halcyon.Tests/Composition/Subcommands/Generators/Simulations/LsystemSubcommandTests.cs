using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class LsystemSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new LsystemSubcommand(), args);

    [Fact]
    public void ItGrowsAlgae()
    {
        var (code, output, _) = Run("--axiom", "A", "--rule", "A=AB", "--rule", "B=A", "--generations", "5");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("ABAABABAABAAB", output.Trim());
    }

    [Fact]
    public void ItUsesFourGenerationsByDefault() => Assert.Equal("ABAABABA", Run("--axiom", "A", "--rule", "A=AB", "--rule", "B=A").Out.Trim());

    [Fact]
    public void ZeroGenerationsPrintsTheAxiom() => Assert.Equal("FX", Run("--axiom", "FX", "--generations", "0").Out.Trim());

    [Fact]
    public void ItDrawsADragonCurve()
    {
        var rows = Run("--axiom", "FX", "--rule", "X=X+YF+", "--rule", "Y=-FX-Y", "--generations", "6", "--draw").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.True(rows.Length > 4);
        Assert.All(rows, row => Assert.All(row.TrimEnd('\r'), character => Assert.Contains(character, "# ")));
    }

    [Fact]
    public void ItDrawsAFixedShape() => Assert.Equal(["##", " #", " #"], Run("--axiom", "FF+FF", "--draw").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')));

    [Fact]
    public void RunawayGrowthFailsWithAMessage()
    {
        var (code, output, error) = Run("--axiom", "F", "--rule", "F=FFFFFF", "--generations", "20");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(string.Empty, output);
        Assert.Contains("halcyon lsystem:", error);
    }

    [Fact]
    public void ADrawingThatIsTooBigFails() =>
        Assert.Equal(ExitCode.Failure, Run("--axiom", "F", "--rule", "F=FF", "--generations", "10", "--draw").Code);

    [Theory]
    [InlineData("--axiom", "A B")]
    [InlineData("--generations", "21")]
    [InlineData("--generations", "-1")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run("--axiom", "A", option, value);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon lsystem", error);
    }

    [Theory]
    [InlineData("AB")]
    [InlineData("A")]
    [InlineData("A=")]
    [InlineData("=B")]
    [InlineData("A=B C")]
    public void ItRefusesBadRules(string rule) => Assert.Equal(SubcommandCatalog.UsageError, Run("--axiom", "A", "--rule", rule).Code);

    [Fact]
    public void ItNeedsAnAxiom() => Assert.Equal(SubcommandCatalog.UsageError, Run("--rule", "A=B").Code);

    [Fact]
    public void ItRefusesPositionalArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run("--axiom", "A", "extra").Code);
}
