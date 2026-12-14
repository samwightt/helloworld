using System.Text.RegularExpressions;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class UuidSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new UuidSubcommand(), args, now: () => new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Utc));

    [Fact]
    public void ItPrintsOneVersion4UuidByDefault()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Matches(new Regex("^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}\n$"), output);
    }

    [Fact]
    public void CountAndSeedGiveReproducibleDistinctValues()
    {
        var first = Run("--count", "5", "--seed", "2").Out;
        var lines = first.TrimEnd('\n').Split('\n');

        Assert.Equal(5, lines.Distinct().Count());
        Assert.Equal(first, Run("--count", "5", "--seed", "2").Out);
    }

    [Fact]
    public void Version7UsesTheClock()
    {
        var expected = new DateTimeOffset(new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Utc)).ToUnixTimeMilliseconds().ToString("x12");
        var line = Run("--version", "7", "--seed", "1").Out.Trim();

        Assert.StartsWith(expected[..8] + "-" + expected[8..], line);
        Assert.Equal('7', line[14]);
    }

    [Fact]
    public void NilIsAllZeros() => Assert.Equal("00000000-0000-0000-0000-000000000000\n", Run("--version", "nil").Out);

    [Fact]
    public void UpperAndNoHyphensChangeTheStyle()
    {
        var line = Run("--upper", "--no-hyphens", "--seed", "1").Out.Trim();

        Assert.Equal(32, line.Length);
        Assert.Equal(line.ToUpperInvariant(), line);
    }

    [Theory]
    [InlineData("--count 0")]
    [InlineData("--count 10001")]
    [InlineData("--version 5")]
    [InlineData("--seed x")]
    [InlineData("extra")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon uuid", error);
    }
}
