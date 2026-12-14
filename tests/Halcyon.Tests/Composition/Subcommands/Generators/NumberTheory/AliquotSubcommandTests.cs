using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class AliquotSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new AliquotSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void AmicablePairsAreNamed() => Assert.Equal(["220 → 284 → 220", "  220 is amicable (a cycle of 2)"], Lines(Run("220").Out));

    [Fact]
    public void PerfectNumbersAreNamed() => Assert.Equal(["6 → 6", "  6 is perfect"], Lines(Run("6").Out));

    [Fact]
    public void SociableCyclesAreNamed() => Assert.Contains("12496 is sociable (a cycle of 5)", Run("12496").Out);

    [Fact]
    public void SequencesThatTerminateSayHowLong() => Assert.Contains("reaches 0 after 7 steps", Run("12").Out);

    [Fact]
    public void OneStepIsSingular() => Assert.Contains("after 1 step\n".Replace("\n", Environment.NewLine), Run("1").Out);

    [Fact]
    public void TheStepLimitIsHonoured() => Assert.Contains("no end found in 3 steps", Run("276", "--steps", "3").Out);

    [Fact]
    public void SeveralNumbersAreEachTraced() => Assert.Equal(4, Lines(Run("6", "220").Out).Length);

    [Theory]
    [InlineData]
    [InlineData("0")]
    [InlineData("x")]
    [InlineData("1000000000001")]
    [InlineData("6", "--steps", "0")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
