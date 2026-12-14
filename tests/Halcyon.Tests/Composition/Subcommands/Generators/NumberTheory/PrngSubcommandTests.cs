using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class PrngSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PrngSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItPrintsTenNumbersByDefault() => Assert.Equal(10, Lines(Run().Out).Length);

    [Fact]
    public void SplitMixHasItsReferenceOutput() =>
        Assert.Equal(["16294208416658607535", "7960286522194355700", "487617019471545679"], Lines(Run("--algorithm", "splitmix64", "--seed", "0", "--count", "3").Out));

    [Fact]
    public void RanduStartsWithTheFamousSequence() => Assert.Equal(["65539", "393225", "1769499"], Lines(Run("--algorithm", "randu", "--count", "3").Out));

    [Fact]
    public void TheSameSeedRepeats() => Assert.Equal(Run("--seed", "9").Out, Run("--seed", "9").Out);

    [Fact]
    public void DifferentSeedsDiffer() => Assert.NotEqual(Run("--seed", "9").Out, Run("--seed", "10").Out);

    [Fact]
    public void ScatterDrawsAFramedGrid()
    {
        var lines = Lines(Run("--scatter", "--count", "300", "--algorithm", "randu").Out);
        Assert.Equal("300 consecutive pairs (x, next x), x across, next x up", lines[0]);
        Assert.Equal(25, lines.Length);
        Assert.All(lines.Skip(1), line => Assert.Matches(@"^\|.{60}\|$", line));
    }

    [Theory]
    [InlineData("--count", "0")]
    [InlineData("--count", "100001")]
    [InlineData("--seed", "-1")]
    [InlineData("--seed", "x")]
    [InlineData("--algorithm", "mersenne")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
