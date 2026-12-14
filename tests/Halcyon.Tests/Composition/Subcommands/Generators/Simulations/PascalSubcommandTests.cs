using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class PascalSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new PascalSubcommand(), args);

    [Fact]
    public void ItDrawsEightRowsByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(8, output.TrimEnd('\n').Split('\n').Length);
        Assert.Contains("35", output);
    }

    [Fact]
    public void RowsSetsTheHeight() => Assert.Equal(3, Run("--rows", "3").Out.TrimEnd('\n').Split('\n').Length);

    [Fact]
    public void ModDrawsAPatternThirtyTwoRowsByDefault()
    {
        var output = Run("--mod", "2").Out;

        Assert.Equal(32, output.TrimEnd('\n').Split('\n').Length);
        Assert.DoesNotContain(output, c => char.IsDigit(c));
    }

    [Fact]
    public void PatternsMayBeTallerThanNumberTriangles()
    {
        Assert.Equal(ExitCode.Success, Run("--mod", "2", "--rows", "100").Code);
        Assert.Equal(SubcommandCatalog.UsageError, Run("--rows", "100").Code);
    }

    [Theory]
    [InlineData("--rows 0")]
    [InlineData("--rows x")]
    [InlineData("--rows 61")]
    [InlineData("--mod 1")]
    [InlineData("--mod x")]
    [InlineData("--mod 1001")]
    [InlineData("--mod 2 --rows 129")]
    [InlineData("extra")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon pascal", error);
    }
}
