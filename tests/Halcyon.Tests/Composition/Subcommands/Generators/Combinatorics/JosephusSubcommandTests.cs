using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class JosephusSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new JosephusSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void TheDefaultIsSevenPeopleEveryThird() =>
        Assert.Equal(["7 people, eliminating every 3rd", "order out: 3 6 2 7 5 1", "survivor: 4 (position 4)"], Lines(Run().Out));

    [Fact]
    public void NamesAreUsedInsteadOfNumbers() =>
        Assert.Equal(["4 people, eliminating every 2nd", "order out: bo di cy", "survivor: ann (position 1)"], Lines(Run("--names", "ann, bo,cy,di", "--skip", "2").Out));

    [Fact]
    public void ALoneSurvivorHasNobodyOut() => Assert.Contains("survivor: 1 (position 1)", Run("--people", "1").Out);

    [Fact]
    public void OrdinalsHandleTeens() => Assert.Contains("every 11th", Run("--skip", "11").Out);

    [Theory]
    [InlineData("--people", "0")]
    [InlineData("--skip", "0")]
    [InlineData("--people", "3", "--names", "a,b")]
    [InlineData("--names", "a,,b")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
