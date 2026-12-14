using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class TspSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new TspSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItFindsAClosedTour() =>
        Assert.Equal(["a -> d -> b -> c -> a", "length 8 (shortest possible)"], Lines(Run("a:0:0", "b:2:2", "c:2:0", "d:0:2").Out));

    [Fact]
    public void OpenSkipsTheReturn() =>
        Assert.Equal(["a -> c -> b", "length 3 (shortest possible)"], Lines(Run("a:0:0", "b:3:0", "c:1:0", "--open").Out));

    [Fact]
    public void ManyPointsAreHonestAboutNotBeingProven()
    {
        var points = Enumerable.Range(0, 15).Select(index => $"p{index}:{index}:{(index * 7) % 5}").ToArray();

        Assert.Contains("good but not proven shortest", Run(points).Out);
    }

    [Theory]
    [InlineData]
    [InlineData("a")]
    [InlineData("a:x:1")]
    [InlineData("a:1:2", "b")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
