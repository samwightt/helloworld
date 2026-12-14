using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class HashSubcommandTests
{
    private const string Abc = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "abc", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new HashSubcommand(), args, input, files);

    [Fact]
    public void ItPrintsASha256ByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(Abc, output.Trim());
    }

    [Theory]
    [InlineData("md5", "900150983cd24fb0d6963f7d28e17f72")]
    [InlineData("SHA1", "a9993e364706816aba3e25717850c26c9cd0d89d")]
    public void ItChoosesTheAlgorithm(string algorithm, string expected) => Assert.Equal(expected, Run(["--algorithm", algorithm]).Out.Trim());

    [Fact]
    public void ItCanWriteCapitals() => Assert.Equal(Abc.ToUpperInvariant(), Run(["--upper"]).Out.Trim());

    [Fact]
    public void ItHashesEachLineOnItsOwn()
    {
        var rows = Run(["--per-line"], "abc\nabc\n").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

        Assert.Equal([$"{Abc}  abc", $"{Abc}  abc"], rows);
    }

    [Fact]
    public void ItReadsAFile() => Assert.Equal(Abc, Run(["a.txt"], "", new() { ["a.txt"] = "abc" }).Out.Trim());

    [Theory]
    [InlineData("--algorithm", "crc")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon hash", error);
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
