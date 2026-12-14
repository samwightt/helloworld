using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class PermtestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new PermtestSubcommand(), args, input);

    [Fact]
    public void ItReportsTheDifferenceAndPValue()
    {
        var (code, output, _) = Run("1 2 3 4 5\n6 7 8 9 10", "--seed", "1", "--permutations", "1000");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("observed difference in means -5", output);
        Assert.Contains("shuffling 1000 times", output);
        Assert.Contains("p = 0.0", output);
    }

    [Fact]
    public void ASeedRepeatsTheOutput() =>
        Assert.Equal(Run("1 2 3 9\n4 5 6 7", "--seed", "9").Out, Run("1 2 3 9\n4 5 6 7", "--seed", "9").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2\n3 4\n5 6")]
    [InlineData("1\n2 3")]
    [InlineData("a b\nc d")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--permutations", "5")]
    [InlineData("--permutations", "999999")]
    [InlineData("--seed", "x")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", option, value).Code);
}
