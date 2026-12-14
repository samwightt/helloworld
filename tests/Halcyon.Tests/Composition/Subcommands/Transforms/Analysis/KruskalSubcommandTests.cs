using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class KruskalSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new KruskalSubcommand(), args, input);

    [Fact]
    public void ItSummarisesGroupsAndTests()
    {
        var (code, output, _) = Run("1 2 3\n4 5 6\n7 8 9");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("group 1: n=3 median 2 mean rank 2", output);
        Assert.Contains("H(2) = 7.2, p = 0.0273", output);
        Assert.Contains("the groups differ", output);
    }

    [Fact]
    public void AlphaChangesTheVerdict() => Assert.Contains("no significant difference", Run("1 2 3\n4 5 6\n7 8 9", "--alpha", "0.01").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2\n3")]
    [InlineData("2 2\n2 2")]
    [InlineData("a b\nc d")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadAlphaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", "--alpha", "0.9").Code);
}
