using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class SpiralSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "123456789\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new SpiralSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItWindsClockwiseByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["123", "894", "765"], Rows(output));
    }

    [Fact]
    public void ItWindsAnticlockwise() => Assert.Equal(["187", "296", "345"], Rows(Run(["--direction", "ANTICLOCKWISE"]).Out));

    [Fact]
    public void ItUsesTheFillCharacter() => Assert.Equal(["abc", "**d", "*fe"], Rows(Run(["--fill", "*"], "abcdef").Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["ab", "dc"], Rows(Run(["in.txt"], "", new() { ["in.txt"] = "abcd" }).Out));

    [Theory]
    [InlineData("--direction", "sideways")]
    [InlineData("--fill", "ab")]
    [InlineData("--fill", " ")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon spiral", error);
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
