using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class HammingSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new HammingSubcommand(), args, input);

    [Fact]
    public void ItEncodesToSevenBitWords() => Assert.Equal("1001100 1110000 1100110 0011001", Run([], "Hi\n").Out.Trim());

    [Fact]
    public void ItDecodesAndReportsNoRepairs()
    {
        var (_, output, error) = Run(["--decode"], "1001100 1110000 1100110 0011001");
        Assert.Equal("Hi", output.Trim());
        Assert.Contains("repaired 0 words", error);
    }

    [Fact]
    public void DamagedWordsAreRepaired()
    {
        var damaged = Run(["--damage", "4", "--seed", "3"], "Hello, world").Out;
        var (_, output, error) = Run(["--decode"], damaged);
        Assert.Equal("Hello, world", output.Trim());
        Assert.Contains("repaired 4 words", error);
    }

    [Fact]
    public void ASingleRepairIsSingular() => Assert.Contains("repaired 1 word" + Environment.NewLine, Run(["--decode"], "1001101 1110000 1100110 0011001").Error);

    [Fact]
    public void TheSameSeedDamagesTheSameWay() => Assert.Equal(Run(["--damage", "3", "--seed", "9"], "abcdef").Out, Run(["--damage", "3", "--seed", "9"], "abcdef").Out);

    [Theory]
    [InlineData("--decode", "101")]
    [InlineData("--decode", "1001100")]
    [InlineData("--decode", "xxxxxxx yyyyyyy")]
    public void BadWordsAreUsageErrors(string flag, string input) => Assert.Equal(SubcommandCatalog.UsageError, Run([flag], input).Code);

    [Fact]
    public void DamagingMoreWordsThanExistIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--damage", "99"], "a").Code);

    [Fact]
    public void DecodeCannotBeCombinedWithDamage() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--decode", "--damage", "1"], "0000000 0000000").Code);
}
