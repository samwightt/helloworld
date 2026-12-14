using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class MtfSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new MtfSubcommand(), args, input);

    [Fact]
    public void ItEncodesToNumbers() => Assert.Equal("110 0 99 99 0 0", Run([], "nnbaaa\n").Out.Trim());

    [Fact]
    public void ItDecodesNumbers() => Assert.Equal("nnbaaa", Run(["--decode"], "110 0 99 99 0 0\n").Out.Trim());

    [Fact]
    public void ItRoundTripsUnicode() => Assert.Equal("héllo ✓", Run(["--decode"], Run([], "héllo ✓").Out).Out.Trim());

    [Theory]
    [InlineData("256")]
    [InlineData("-1")]
    [InlineData("x")]
    [InlineData("1.5")]
    public void BadNumbersAreUsageErrors(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run(["--decode"], input).Code);
}
