using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class FreqSubcommandTests
{
    private const string Text = "the cat and the dog and the bird\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new FreqSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItCountsWordsByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["the 3", "and 2", "bird 1", "cat 1", "dog 1"], Rows(output));
    }

    [Fact]
    public void ItLimitsToTheTop() => Assert.Equal(["the 3", "and 2"], Rows(Run(["--top", "2"]).Out));

    [Theory]
    [InlineData("letters", "d 4")]
    [InlineData("CHARACTERS", "d 4")]
    [InlineData("pairs", "he 3")]
    [InlineData("lines", "the cat and the dog and the bird 1")]
    public void ItCountsOtherUnits(string unit, string first) => Assert.Equal(first, Rows(Run(["--by", unit]).Out)[0]);

    [Fact]
    public void ItCanIgnoreCase() => Assert.Equal(["a 2"], Rows(Run(["--ignore-case"], "A a").Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["x 1"], Rows(Run(["f.txt"], "", new() { ["f.txt"] = "x" }).Out));

    [Fact]
    public void ItsOutputIsWhatChartReads()
    {
        var chart = SubcommandTestHost.Run(new ChartSubcommand(), [], Run([]).Out);

        Assert.Equal(ExitCode.Success, chart.Code);
        Assert.Contains("the", chart.Out);
    }

    [Theory]
    [InlineData("--by", "syllables")]
    [InlineData("--top", "0")]
    [InlineData("--top", "1001")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon freq", error);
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
