using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class NormtestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new NormtestSubcommand(), args, input);

    [Fact]
    public void SymmetricBellShapedDataIsConsistentWithNormal()
    {
        var (code, output, _) = Run("-2 -1 -1 0 0 0 0 1 1 2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("10 values: skewness 0", output);
        Assert.Contains("consistent with a normal distribution", output);
    }

    [Fact]
    public void ALongTailIsNamed()
    {
        var (_, output, _) = Run(string.Join(' ', Enumerable.Range(0, 30).Select(i => Math.Exp(i / 5.0).ToString(System.Globalization.CultureInfo.InvariantCulture))));

        Assert.Contains("not normal", output);
        Assert.Contains("a long right tail", output);
    }

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("2 2 2 2 2 2 2 2 2")]
    [InlineData("a b c d e f g h")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadAlphaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("1 2 3 4 5 6 7 8", "--alpha", "0.9").Code);
}
