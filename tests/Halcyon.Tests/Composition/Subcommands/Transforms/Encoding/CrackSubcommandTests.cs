using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Domain.Ciphers;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class CrackSubcommandTests
{
    private const string Plain =
        "It was the best of times, it was the worst of times, it was the age of wisdom, it was the age of foolishness, "
        + "it was the epoch of belief, it was the epoch of incredulity, it was the season of light, it was the season of darkness.";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new CrackSubcommand(), args, input, files);

    [Fact]
    public void ItBreaksAShiftCipherAndPrintsTheShiftAndText()
    {
        var (code, output, _) = Run([], new ShiftCipher(7).Encode(Plain));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("shift: 7" + Environment.NewLine + Plain, output);
    }

    [Fact]
    public void ItBreaksAVigenereCipherAndPrintsTheKeyAndText()
    {
        var (code, output, _) = Run(["--method", "vigenere"], new VigenereCipher("LEMON").Encode(Plain));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("key: LEMON" + Environment.NewLine + Plain, output);
    }

    [Fact]
    public void TopListsSeveralShiftCandidatesWithPreviews()
    {
        var lines = Run(["--top", "3"], new ShiftCipher(5).Encode(Plain)).Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lines.Length);
        Assert.StartsWith("shift 5: It was the best", lines[0]);
        Assert.EndsWith("...", lines[0].TrimEnd('\r'));
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.StartsWith("shift: 1", Run(["secret.txt"], "", new() { ["secret.txt"] = new ShiftCipher(1).Encode(Plain) }).Out);

    [Fact]
    public void TextWithoutLettersFails()
    {
        var (code, _, error) = Run([], "123 456");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no letters", error);
    }

    [Theory]
    [InlineData("--method", "rot47")]
    [InlineData("--max-key", "0")]
    [InlineData("--max-key", "21")]
    [InlineData("--top", "27")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value], "abc");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon crack", error);
    }
}
