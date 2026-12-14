using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class FilterSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new FilterSubcommand(), args, input);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItAveragesByDefault() => Assert.Equal(["1", "1.5", "2", "3", "4"], Lines(Run("1 2 3 4 5", "--window", "3").Out));

    [Theory]
    [InlineData("sum", "1 3 6 10")]
    [InlineData("diff", "1 1 1")]
    [InlineData("minmax", "0 0.333333 0.666667 1")]
    [InlineData("exponential", "1 1.3 1.81 2.467")]
    public void EachMethodTransformsTheSeries(string method, string expected) => Assert.Equal(expected.Split(' '), Lines(Run("1 2 3 4", "--method", method).Out));

    [Fact]
    public void MedianRemovesSpikes() => Assert.Equal(["1", "1.5", "2", "4", "5", "5"], Lines(Run("1 2 30 4 5 6", "--method", "median", "--window", "3").Out));

    [Fact]
    public void DigitsRound() => Assert.Equal("0.33", Lines(Run("1 2 4", "--method", "minmax", "--digits", "2").Out)[1]);

    [Fact]
    public void ItReadsCommaSeparatedNumbers() => Assert.Equal(["1", "3", "6"], Lines(Run("1,2,3", "--method", "sum").Out));

    [Theory]
    [InlineData("1 x")]
    [InlineData("")]
    public void BadSeriesAreRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ASingleValueCannotBeDifferenced() => Assert.Equal(ExitCode.Of(2), Run("5", "--method", "diff").Code);

    [Theory]
    [InlineData("--method", "blur")]
    [InlineData("--window", "0")]
    [InlineData("--alpha", "0")]
    [InlineData("--digits", "20")]
    public void BadOptionsAreRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run("1 2 3", args).Code);
}
