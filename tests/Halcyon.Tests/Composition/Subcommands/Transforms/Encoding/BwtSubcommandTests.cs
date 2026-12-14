using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class BwtSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new BwtSubcommand(), args, input);

    [Fact]
    public void ItTransforms() => Assert.Equal("3:nnbaaa", Run([], "banana\n").Out.Trim());

    [Fact]
    public void ItDecodes() => Assert.Equal("banana", Run(["--decode"], "3:nnbaaa\n").Out.Trim());

    [Fact]
    public void TheTextMayContainColons() => Assert.Equal("a:b:c", Run(["--decode"], Run([], "a:b:c").Out).Out.Trim());

    [Theory]
    [InlineData("", false)]
    [InlineData("two\nlines", false)]
    [InlineData("nocolon", true)]
    [InlineData("x:abc", true)]
    [InlineData("9:abc", true)]
    [InlineData(":abc", true)]
    public void BadInputIsAUsageError(string input, bool decode) =>
        Assert.Equal(SubcommandCatalog.UsageError, Run(decode ? ["--decode"] : [], input).Code);
}
