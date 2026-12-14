using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SoundexSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new SoundexSubcommand(), args, input);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void EachWordGetsACode() => Assert.Equal(["Robert R163", "Rubin R150"], Lines(Run([], "Robert Rubin\n").Out));

    [Fact]
    public void GroupGathersSoundAlikes() => Assert.Equal(["R163: Robert Rupert", "S530: smith smyth"], Lines(Run(["--group"], "Robert smith Rupert smyth robert").Out));

    [Fact]
    public void RefinedUsesTheLongerCodes() => Assert.Equal(["Braz B1905", "Caren C30908"], Lines(Run(["--algorithm", "refined"], "Braz Caren").Out));

    [Fact]
    public void WordsWithoutLettersAreSkipped() => Assert.Equal(["Lee L000"], Lines(Run([], "42 Lee ---").Out));

    [Theory]
    [InlineData("")]
    [InlineData("123 456")]
    public void NothingToEncodeIsAUsageError(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run([], input).Code);

    [Fact]
    public void UnknownAlgorithmsAreUsageErrors() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--algorithm", "metaphone"], "x").Code);
}
