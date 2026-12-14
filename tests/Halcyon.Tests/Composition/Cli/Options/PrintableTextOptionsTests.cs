using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class PrintableTextOptionsTests
{
    private static Dictionary<string, string> With(params (string Option, string Text)[] given) =>
        given.ToDictionary(pair => pair.Option, pair => pair.Text);

    [Fact]
    public void TryRead_WithNothingGivenOrPrintableText_IsFine()
    {
        Assert.True(PrintableTextOptions.TryRead(With(), ["--prefix", "--suffix"], out var problem));
        Assert.Null(problem);
        Assert.True(PrintableTextOptions.TryRead(With(("--prefix", "* ")), ["--prefix", "--suffix"], out _));
    }

    [Fact]
    public void TryRead_NamesTheFirstOptionWithUnprintableText()
    {
        Assert.False(PrintableTextOptions.TryRead(With(("--suffix", "a\tb"), ("--prefix", "x\ty")), ["--prefix", "--suffix"], out var problem));
        Assert.StartsWith("--prefix cannot be used: ", problem);
    }

    [Fact]
    public void TryUse_ExplainsWhyTextIsRefused()
    {
        Assert.True(PrintableTextOptions.TryUse("ok", out var reason));
        Assert.Equal("", reason);
        Assert.False(PrintableTextOptions.TryUse("a\tb", out reason));
        Assert.NotEmpty(reason);
    }

    [Fact]
    public void Methods_RejectNulls()
    {
        Assert.Throws<ArgumentNullException>(() => PrintableTextOptions.TryRead(null!, [], out _));
        Assert.Throws<ArgumentNullException>(() => PrintableTextOptions.TryRead(With(), null!, out _));
        Assert.Throws<ArgumentNullException>(() => PrintableTextOptions.TryUse(null!, out _));
    }
}
