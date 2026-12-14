using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli.Options;

public class AlignmentOptionsTests
{
    private static (bool Ok, LineAlignment Alignment, string? Problem) Read(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = AlignmentOptions.TryRead(values, out var alignment, out var problem);
        return (ok, alignment, problem);
    }

    [Fact]
    public void TryRead_WithNoOptions_IsNoAlignment() =>
        Assert.Equal((true, LineAlignment.None, (string?)null), Read());

    [Fact]
    public void TryRead_WithAnAlignmentOnly_UsesTheDefaultWidthAndSpaces()
    {
        var (ok, alignment, _) = Read("--align", "right");

        Assert.True(ok);
        Assert.Equal(LineAlignment.DefaultWidth, alignment.Width);
        Assert.Equal(' ', alignment.Fill);
    }

    [Fact]
    public void TryRead_WithWidthAndFill_UsesThem()
    {
        var (ok, alignment, _) = Read("--align", "center", "--width", "30", "--fill", ".");

        Assert.True(ok);
        Assert.Equal(30, alignment.Width);
        Assert.Equal('.', alignment.Fill);
    }

    [Theory]
    [InlineData("--width", "10", "--width needs --align, to say where in that width the line goes.")]
    [InlineData("--fill", ".", "--fill needs --align, to say which padding to fill.")]
    public void TryRead_WithoutAlign_RefusesWidthAndFill(string option, string value, string expected) =>
        Assert.Equal(expected, Read(option, value).Problem);

    [Fact]
    public void TryRead_WithAnUnknownAlignment_ListsTheChoices() =>
        Assert.StartsWith("Unknown alignment 'up'. Choose one of:", Read("--align", "up").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("x")]
    public void TryRead_WithABadWidth_IsAProblem(string width) =>
        Assert.Equal($"--width needs a whole number from 1 to {LineAlignment.MostWidth}, not '{width}'.", Read("--align", "left", "--width", width).Problem);

    [Fact]
    public void TryRead_WithAMultiCharacterFill_IsAProblem() =>
        Assert.Equal("--fill needs a single printable character, not '..'.", Read("--align", "left", "--fill", "..").Problem);

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => AlignmentOptions.TryRead(null!, out _, out _));
}
