using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class CipherSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "") =>
        SubcommandTestHost.Run(new CipherSubcommand(), args, input);

    [Theory]
    [InlineData("caesar hello", "khoor")]
    [InlineData("caesar hello --shift 1", "ifmmp")]
    [InlineData("caesar hello --shift -1", "gdkkn")]
    [InlineData("rot13 hello world", "uryyb jbeyq")]
    [InlineData("atbash abc", "zyx")]
    [InlineData("vigenere attack at dawn --key lemon", "lxfopv ef rnhr")]
    [InlineData("morse sos", "... --- ...")]
    public void ItEncodesTheRestOfTheArguments(string spaced, string expected)
    {
        var (code, output, _) = Run(spaced.Split(' '));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(expected + "\n", output);
    }

    [Theory]
    [InlineData("caesar khoor --decode", "hello")]
    [InlineData("rot13 uryyb --decode", "hello")]
    [InlineData("vigenere lxfopv --key lemon --decode", "attack")]
    public void Decode_ReversesIt(string spaced, string expected) =>
        Assert.Equal(expected + "\n", Run(spaced.Split(' ')).Out);

    [Fact]
    public void Dash_ReadsTheTextFromStandardInput() =>
        Assert.Equal("uryyb\n", Run(["rot13", "-"], "hello\r\n").Out);

    [Theory]
    [InlineData("", "Give a method")]
    [InlineData("rot13", "Give a method")]
    [InlineData("nope text", "Unknown method 'nope'. Choose one of: caesar, rot13, atbash, vigenere, morse.")]
    [InlineData("vigenere text", "vigenere needs a key word.")]
    [InlineData("vigenere text --key a1", "The key must be one or more letters A to Z.")]
    [InlineData("morse hi!", "Morse code has no symbol for '!'")]
    [InlineData("morse --decode xyz", "'xyz' is not a Morse letter")]
    [InlineData("caesar x --shift y", "--shift needs a whole number, not 'y'.")]
    [InlineData("caesar x --shift 99999999", "--shift must be between")]
    [InlineData("caesar x --bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon cipher", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new CipherSubcommand();

        Assert.Equal("cipher", command.Name);
        Assert.Contains("caesar", command.Summary);
    }
}
