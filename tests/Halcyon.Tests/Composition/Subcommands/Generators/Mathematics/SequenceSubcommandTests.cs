using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class SequenceSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SequenceSubcommand(), args);

    [Fact]
    public void ItListsTenTermsOnePerLine()
    {
        var (code, output, _) = Run("fibonacci");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("0\n1\n1\n2\n3\n5\n8\n13\n21\n34\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void CountStartAndSeparatorShapeTheList() =>
        Assert.Equal("5, 8, 13" + Environment.NewLine, Run("FIBONACCI", "--count", "3", "--start", "5", "--separator", ", ").Out);

    [Fact]
    public void CollatzStartsFromTheGivenValue() =>
        Assert.Equal("6 3 10 5 16 8 4 2 1" + Environment.NewLine, Run("collatz", "--start", "6", "--count", "50", "--separator", " ").Out);

    [Fact]
    public void CollatzDefaultsTo27ButStopsAtTheCount() =>
        Assert.Equal("27 82 41" + Environment.NewLine, Run("collatz", "--count", "3", "--separator", " ").Out);

    [Theory]
    [InlineData("nonsense")]
    [InlineData("primes", "--count", "0")]
    [InlineData("primes", "--start", "-1")]
    [InlineData("collatz", "--start", "0")]
    [InlineData("primes", "extra")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon sequence", error);
    }

    [Fact]
    public void ItNeedsASequenceName() => Assert.Equal(SubcommandCatalog.UsageError, Run().Code);
}
