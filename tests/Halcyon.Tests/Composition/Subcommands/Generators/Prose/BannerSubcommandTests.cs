using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class BannerSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "") =>
        SubcommandTestHost.Run(new BannerSubcommand(), args, input);

    [Fact]
    public void ItDrawsTheArgumentsJoinedBySpaces()
    {
        var (code, output, _) = Run(["hi", "there"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(BlockLetters.Draw("hi there", '#', 1, 0) + "\n", output);
    }

    [Fact]
    public void FillSpacingAndWidth_ArePassedOn() =>
        Assert.Equal(BlockLetters.Draw("ab cd", '*', 2, 20) + "\n", Run(["ab", "cd", "--fill", "*", "--spacing", "2", "--width", "20"]).Out);

    [Fact]
    public void Dash_DrawsEachLineOfStandardInputSeparatedByABlankLine()
    {
        var (_, output, _) = Run(["-"], "ab\r\n\r\ncd\n");

        Assert.Equal(BlockLetters.Draw("ab", '#', 1, 0) + "\n\n" + BlockLetters.Draw("cd", '#', 1, 0) + "\n", output);
    }

    [Theory]
    [InlineData("", "Give the text to draw")]
    [InlineData("a@b", "Cannot draw '@'")]
    [InlineData("a --fill ab", "--fill needs one visible character, not 'ab'")]
    [InlineData("a --fill _x", "--fill needs one visible character")]
    [InlineData("a --spacing 99", "--spacing must be between 0 and 10.")]
    [InlineData("a --width 0", "--width must be between 1 and 1000.")]
    [InlineData("a --spacing x", "--spacing needs a whole number, not 'x'.")]
    [InlineData("a --bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon banner", error);
    }

    [Fact]
    public void AControlCharacterAsFill_IsRefused()
    {
        var (code, _, error) = Run(["a", "--fill", "\t"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("--fill needs one visible character", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new BannerSubcommand();

        Assert.Equal("banner", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
