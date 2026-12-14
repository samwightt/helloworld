using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class CfracSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CfracSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ARationalShowsTermsAndConvergents() =>
        Assert.Equal(["415/93 = [4; 2, 6, 7]", "  4", "  9/2", "  58/13", "  415/93"], Lines(Run("415/93").Out));

    [Fact]
    public void NegativesAreTypedAfterTheDoubleDash() => Assert.Contains("-7/2 = [-4; 2]", Run("--", "-3.5").Out);

    [Fact]
    public void SquareRootsShowTheirPeriod() =>
        Assert.Equal(["√2 = [1; (2)]", "  1", "  3/2", "  7/5", "  17/12"], Lines(Run("--sqrt", "2", "--terms", "4").Out));

    [Fact]
    public void PerfectSquaresAreASingleTerm() => Assert.Equal(["√16 = [4]", "  4"], Lines(Run("--sqrt", "16").Out));

    [Fact]
    public void EgyptianFractionsAreListed() =>
        Assert.Equal(["4/13 = 1/4 + 1/18 + 1/468", "7/3 = 2 + 1/3"], Lines(Run("--egyptian", "4/13", "7/3").Out));

    [Theory]
    [InlineData]
    [InlineData("abc")]
    [InlineData("1/0")]
    [InlineData("--sqrt", "2.5")]
    [InlineData("--sqrt", "0")]
    [InlineData("--egyptian", "0")]
    [InlineData("--sqrt", "--egyptian", "4")]
    [InlineData("--terms", "0", "1/2")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
