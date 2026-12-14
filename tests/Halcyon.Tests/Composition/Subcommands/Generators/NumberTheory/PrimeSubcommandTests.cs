using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class PrimeSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PrimeSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItGivesAVerdictForEachNumber() =>
        Assert.Equal(["97: prime", "100: composite (divisible by 2)", "1: neither prime nor composite"], Lines(Run("97", "100", "1").Out));

    [Fact]
    public void NeighboursAreListed() =>
        Assert.Equal(["97: prime", "  previous prime 89", "  next prime 101"], Lines(Run("97", "--neighbours").Out));

    [Fact]
    public void ZeroAndOneHaveNoPreviousPrime() => Assert.Contains("previous prime none", Run("1", "--neighbours").Out);

    [Fact]
    public void TheTopOfTheRangeHasNoNextPrimeInRange() =>
        Assert.Contains("next prime beyond the supported range", Run("3317044064679887385961980", "--neighbours").Out);

    [Fact]
    public void BigPrimesAreProvedQuickly() => Assert.Contains("2305843009213693951: prime", Run("2305843009213693951").Out);

    [Fact]
    public void ComposedHugeNumbersWithNoSmallFactorAreStillComposite() =>
        Assert.Equal(["3825123056546413051: composite (divisible by 149491)"], Lines(Run("3825123056546413051").Out));

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("3317044064679887385961981")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
