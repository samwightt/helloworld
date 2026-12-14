using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class MatrixSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "1 2\n3 4\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new MatrixSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItShowsTheMatrixByDefault() => Assert.Equal(["1  2", "3  4"], Lines(Run([]).Out));

    [Theory]
    [InlineData("det", "-2")]
    [InlineData("rank", "2")]
    public void ItPrintsScalars(string operation, string expected) => Assert.Equal([expected], Lines(Run(["--op", operation]).Out));

    [Fact]
    public void InverseStaysExact() => Assert.Equal([" -2     1", "3/2  -1/2"], Lines(Run(["--op", "inverse"]).Out));

    [Fact]
    public void TransposeAndRrefAndPowerWork()
    {
        Assert.Equal(["1  3", "2  4"], Lines(Run(["--op", "transpose"]).Out));
        Assert.Equal(["1  0", "0  1"], Lines(Run(["--op", "rref"]).Out));
        Assert.Equal(["7  10", "15  22"], Lines(Run(["--op", "power"]).Out).Select(l => string.Join("  ", l.Split(' ', StringSplitOptions.RemoveEmptyEntries))));
        Assert.Equal(["37  54", "81  118"], Lines(Run(["--op", "power", "--power", "3"]).Out).Select(l => string.Join("  ", l.Split(' ', StringSplitOptions.RemoveEmptyEntries))));
    }

    [Fact]
    public void DecimalsAndRatiosAreExact() => Assert.Equal(["1/2"], Lines(Run(["--op", "det"], "0.5").Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["6"], Lines(Run(["m.txt", "--op", "det"], "", new() { ["m.txt"] = "2 0\n0 3" }).Out));

    [Theory]
    [InlineData("--op", "inverse")]
    [InlineData("--op", "det")]
    public void ProblemsWithTheMatrixFail(string option, string value)
    {
        var (code, _, error) = Run([option, value], option == "--op" && value == "det" ? "1 2 3" : "1 2\n2 4");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon matrix", error);
    }

    [Fact]
    public void AMalformedMatrixFails() => Assert.Equal(ExitCode.Failure, Run([], "1 x").Code);

    [Theory]
    [InlineData("--op", "eigen")]
    [InlineData("--power", "65")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon matrix", error);
    }
}
