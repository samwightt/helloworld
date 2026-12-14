using Halcyon.Composition.Cli;
using Xunit;

namespace Halcyon.Tests.Composition.Cli;

public class OptionScannerTests
{
    private static readonly OptionScanner Scanner = new(["--a", "--b", "--flag", "--blank"], ["--flag"], ["--blank"]);

    [Fact]
    public void Scan_WithNoArguments_FindsNothing()
    {
        var result = Scanner.Scan([]);

        Assert.Null(result.Problem);
        Assert.Empty(result.Values);
    }

    [Fact]
    public void Scan_MapsOptionsToTheirValuesAndFlagsToEmpty()
    {
        var result = Scanner.Scan(["--a", "1", "--flag", "--b", "2"]);

        Assert.Null(result.Problem);
        Assert.Equal("1", result.Values["--a"]);
        Assert.Equal("", result.Values["--flag"]);
        Assert.Equal("2", result.Values["--b"]);
    }

    [Theory]
    [InlineData("Unknown argument 'x'.", "x")]
    [InlineData("--a was given more than once.", "--a", "1", "--a", "2")]
    [InlineData("--flag was given more than once.", "--flag", "--flag")]
    [InlineData("--a needs a value.", "--a")]
    [InlineData("--a needs a value that is not blank.", "--a", " ")]
    public void Scan_ReportsTheFirstShapeProblem(string problem, params string[] args)
    {
        var result = Scanner.Scan(args);

        Assert.Equal(problem, result.Problem);
        Assert.Empty(result.Values);
    }

    [Fact]
    public void Scan_AllowsABlankValueWhereTheOptionPermitsIt() =>
        Assert.Equal(" ", Scanner.Scan(["--blank", " "]).Values["--blank"]);

    [Fact]
    public void Scan_WithNullArguments_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Scanner.Scan(null!));
}
