using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class PaintSubcommandTests
{
    private const string Esc = "\u001b";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "hello world\n", Func<string, string?>? environment = null) =>
        SubcommandTestHost.Run(new PaintSubcommand(), args, input, environment: environment);

    [Fact]
    public void ItColoursTheText()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains(Esc + "[38;2;", output);
        Assert.EndsWith("\n", output);
    }

    [Theory]
    [InlineData("rainbow", "characters")]
    [InlineData("FIRE", "words")]
    [InlineData("ocean", "lines")]
    [InlineData("forest", "characters")]
    public void ItAcceptsEverySchemeAndUnit(string scheme, string unit)
    {
        var (code, painted, _) = Run(["--scheme", scheme, "--by", unit]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("hello world\n", Run(["--strip"], painted).Out);
    }

    [Fact]
    public void StripRemovesTheCodes()
    {
        var painted = Run([]).Out;

        Assert.Equal("hello world\n", Run(["--strip"], painted).Out);
    }

    [Fact]
    public void NoColorPassesTheTextThrough() =>
        Assert.Equal("hello world\n", Run([], environment: name => name == "NO_COLOR" ? "1" : null).Out);

    [Fact]
    public void AnEmptyNoColorDoesNotCount() => Assert.Contains(Esc, Run([], environment: name => name == "NO_COLOR" ? "" : null).Out);

    [Fact]
    public void StripWorksEvenWithNoColor() =>
        Assert.Equal("a\n", Run(["--strip"], $"{Esc}[1ma{Esc}[0m\n", name => name == "NO_COLOR" ? "1" : null).Out);

    [Theory]
    [InlineData("--scheme", "neon")]
    [InlineData("--by", "paragraphs")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon paint", error);
    }
}
