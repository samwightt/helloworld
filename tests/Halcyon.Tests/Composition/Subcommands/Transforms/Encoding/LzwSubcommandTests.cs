using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class LzwSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new LzwSubcommand(), args, input);

    [Fact]
    public void ItCompressesToCodes() => Assert.Equal("84 79 66 69 79 82 78 79 84 256 258 260 265 259 261 263", Run([], "TOBEORNOTTOBEORTOBEORNOT\n").Out.Trim());

    [Fact]
    public void ItDecompressesCodes() => Assert.Equal("TOBEORNOT", Run(["--decode"], "84 79 66 69 79 82 78 79 84").Out.Trim());

    [Fact]
    public void StepsShowTheDictionaryGrowing() =>
        Assert.Equal(
            ["emit 97 for 'a'   learn 256 = 'ab'", "emit 98 for 'b'   learn 257 = 'ba'", "emit 256 for 'ab'   learn 258 = 'aba'", "emit 256 for 'ab'"],
            Run(["--steps"], "ababab").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void ItRoundTripsUnicode() => Assert.Equal("héllo héllo ✓", Run(["--decode"], Run([], "héllo héllo ✓").Out).Out.Trim());

    [Theory]
    [InlineData("--decode", "x")]
    [InlineData("--decode", "300")]
    [InlineData("--decode", "-1")]
    public void BadCodesAreUsageErrors(string flag, string input) => Assert.Equal(SubcommandCatalog.UsageError, Run([flag], input).Code);

    [Fact]
    public void DecodeAndStepsCannotBeCombined() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--decode", "--steps"], "65").Code);
}
