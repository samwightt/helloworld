using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class CryptogramSubcommandTests
{
    private const string Key = "EFYZKUMDXHIRPQNCLWGJOSAVTB";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new CryptogramSubcommand(), args, input);

    [Fact]
    public void ItEncodesWithTheSeededKeyAndCanShowIt()
    {
        var (code, output, error) = Run("Meet me at noon, by the old bridge.", "--seed", "4", "--show-key");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("PKKJ PK EJ QNNQ, FT JDK NRZ FWXZMK.", output);
        Assert.Equal($"key: {Key}" + Environment.NewLine, error);
    }

    [Fact]
    public void AGivenKeyEncodesAndDecodes()
    {
        var encoded = Run("Meet me", "--key", Key).Out;

        Assert.Equal("PKKJ PK", encoded);
        Assert.Equal("MEET ME", Run(encoded, "--key", Key, "--decode").Out);
    }

    [Fact]
    public void DecodingNeedsAKey() => Assert.Equal(SubcommandCatalog.UsageError, Run("abc", "--decode").Code);

    [Fact]
    public void ABadKeyIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run("abc", "--key", "ABC").Code);

    [Fact]
    public void WithoutAKeyNothingIsPrintedOnStandardError() => Assert.Equal("", Run("abc", "--seed", "1").Error);
}
