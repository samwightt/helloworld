using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class RotateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "abc\ndef\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new RotateSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItTurnsAQuarterClockwiseByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["da", "eb", "fc"], Rows(output));
    }

    [Fact]
    public void ItTurnsAHalf() => Assert.Equal(["fed", "cba"], Rows(Run(["--turn", "180"]).Out));

    [Fact]
    public void ItFlips() => Assert.Equal(["def", "abc"], Rows(Run(["--turn", "0", "--flip", "VERTICAL"]).Out));

    [Fact]
    public void ItFlipsBeforeTurning() => Assert.Equal(["fc", "eb", "da"], Rows(Run(["--flip", "horizontal"]).Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["ca", " b"], Rows(Run(["in.txt"], "", new() { ["in.txt"] = "ab\nc" }).Out));

    [Theory]
    [InlineData("--turn", "45")]
    [InlineData("--flip", "diagonal")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon rotate", error);
    }

    [Fact]
    public void ItRefusesExtraArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run(["a", "b"]).Code);

    [Fact]
    public void ItReportsAnUnreadableFile()
    {
        var (code, _, error) = Run(["missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'missing.txt'", error);
    }
}
