using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class CodecSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "hello\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new CodecSubcommand(), args, input, files);

    [Fact]
    public void ItEncodesBase64ByDefaultWithoutTheTrailingNewline() =>
        Assert.Equal("aGVsbG8=", Run([]).Out.Trim());

    [Theory]
    [InlineData("hex", "68656c6c6f")]
    [InlineData("HEX", "68656c6c6f")]
    [InlineData("url", "hello")]
    [InlineData("binary", "01101000 01100101 01101100 01101100 01101111")]
    public void ItEncodesInTheChosenFormat(string format, string expected) =>
        Assert.Equal(expected, Run(["--format", format]).Out.Trim());

    [Fact]
    public void ItDecodes()
    {
        var (code, output, _) = Run(["--format", "hex", "--decode"], "68656c6c6f\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("hello", output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal("aGk=", Run(["in.txt"], "", new() { ["in.txt"] = "hi" }).Out.Trim());

    [Theory]
    [InlineData("--format", "rot13")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon codec", error);
    }

    [Fact]
    public void ItRefusesInputThatCannotBeDecoded()
    {
        var (code, _, error) = Run(["--decode"], "!!!");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon codec", error);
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
