using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class LifeSubcommandTests
{
    private const string Blinker = ".....\n..#..\n..#..\n..#..\n.....\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Blinker, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new LifeSubcommand(), args, input, files);

    [Fact]
    public void ItPrintsTheLastGenerationOfAPattern()
    {
        var (code, output, _) = Run(["-", "--generations", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(".....\n.....\n.###.\n.....\n.....\n", output);
    }

    [Fact]
    public void ZeroGenerationsPrintsTheStart() => Assert.Equal(Blinker, Run(["-", "--generations", "0"]).Out);

    [Fact]
    public void FramesPrintsEveryGenerationSeparatedByBlankLines()
    {
        var frames = Run(["-", "--generations", "2", "--frames"]).Out.TrimEnd().Split("\n\n");

        Assert.Equal(3, frames.Length);
        Assert.Equal(frames[0], frames[2]);
        Assert.NotEqual(frames[0], frames[1]);
    }

    [Fact]
    public void ItReadsAPatternFile() =>
        Assert.Equal(Blinker, Run(["p", "--generations", "2"], files: new() { ["p"] = Blinker }).Out);

    [Fact]
    public void WithoutAPatternItStartsRandomlyAndReproducibly()
    {
        var first = Run(["--seed", "3", "--width", "12", "--height", "6"]).Out;

        Assert.Equal(6, first.TrimEnd().Split('\n').Length);
        Assert.All(first.TrimEnd().Split('\n'), line => Assert.Equal(12, line.Length));
        Assert.Equal(first, Run(["--seed", "3", "--width", "12", "--height", "6"]).Out);
    }

    [Fact]
    public void DensityZeroStaysEmpty() =>
        Assert.DoesNotContain('#', Run(["--density", "0", "--width", "5", "--height", "5"]).Out);

    [Theory]
    [InlineData("--width 2")]
    [InlineData("--height 101")]
    [InlineData("--density 101")]
    [InlineData("--generations 1001")]
    [InlineData("--seed x")]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon life", error);
    }

    [Fact]
    public void AnEmptyPatternIsRefused()
    {
        var (code, _, error) = Run(["-"], "\n");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("The pattern has no rows.", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon life: cannot read 'nope'", error);
    }
}
