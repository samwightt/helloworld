using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class BarcodeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BarcodeSubcommand(), args);

    [Fact]
    public void ItDrawsTheBarsInBlockCharacters()
    {
        var (code, output, _) = Run("1");

        Assert.Equal(ExitCode.Success, code);
        var lines = output.TrimEnd().Split(Environment.NewLine);
        Assert.Equal(5, lines.Length);
        Assert.StartsWith("  █   █", lines[0]);
    }

    [Fact]
    public void AsciiUsesHashes() => Assert.StartsWith("  #   #", Run("1", "--ascii").Out);

    [Fact]
    public void HeightScaleAndLabelAreHonoured()
    {
        var lines = Run("a", "--ascii", "--height", "2", "--scale", "2", "--label").Out.TrimEnd().Split(Environment.NewLine);

        Assert.Equal(3, lines.Length);
        Assert.StartsWith("  ##      ##", lines[0]);
        Assert.Equal("  A", lines[2]);
    }

    [Theory]
    [InlineData]
    [InlineData("a", "b")]
    [InlineData("a_b")]
    [InlineData("a", "--height", "0")]
    [InlineData("a", "--scale", "9")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
