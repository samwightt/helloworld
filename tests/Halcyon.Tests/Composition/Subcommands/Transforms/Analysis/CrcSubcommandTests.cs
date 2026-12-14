using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class CrcSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new CrcSubcommand(), args, input);

    [Fact]
    public void Crc32IsTheDefault() => Assert.Equal("cbf43926", Run([], "123456789").Out.Trim());

    [Theory]
    [InlineData("crc32c", "e3069283")]
    [InlineData("crc16-modbus", "4b37")]
    [InlineData("crc16-xmodem", "31c3")]
    [InlineData("crc8", "f4")]
    public void AlgorithmsAreSelectable(string algorithm, string expected) => Assert.Equal(expected, Run(["--algorithm", algorithm], "123456789").Out.Trim());

    [Fact]
    public void UpperUsesCapitals() => Assert.Equal("CBF43926", Run(["--upper"], "123456789").Out.Trim());

    [Fact]
    public void PerLineChecksumsEachLine() =>
        Assert.Equal(["cbf43926  123456789", "00000000  "], Run(["--per-line"], "123456789\n\n").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Select(line => line));

    [Fact]
    public void UnknownAlgorithmsAreUsageErrors() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--algorithm", "crc64"], "x").Code);
}
