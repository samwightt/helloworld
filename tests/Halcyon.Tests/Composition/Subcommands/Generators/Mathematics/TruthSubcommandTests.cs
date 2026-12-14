using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class TruthSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new TruthSubcommand(), args, input);

    [Fact]
    public void ItDrawsATruthTableAndClassifiesIt()
    {
        var (code, output, _) = Run("p xor q\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("p q | result\n0 0 | 0\n0 1 | 1\n1 0 | 1\n1 1 | 0\ncontingent (2 of 4 rows true)\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void TautologiesAndContradictionsAreNamed()
    {
        Assert.Contains("tautology", Run("a or not a").Out);
        Assert.Contains("contradiction", Run("a and not a").Out);
    }

    [Fact]
    public void SeveralExpressionsGetOneTableEach()
    {
        var (_, output, _) = Run("a\nb or c\n# skipped\n");

        Assert.Contains("a" + Environment.NewLine + "a | result", output);
        Assert.Contains("b or c" + Environment.NewLine + "b c | result", output);
    }

    [Fact]
    public void EquivalentChecksTwoExpressions()
    {
        Assert.Equal("equivalent" + Environment.NewLine, Run("not (a and b)\n!a | !b\n", "--equivalent").Out);

        var (code, output, _) = Run("a -> b\nb -> a\n", "--equivalent");
        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("not equivalent: they differ when a=0, b=1", output);
    }

    [Theory]
    [InlineData("a and\n")]
    [InlineData("")]
    public void BadInputIsRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void EquivalentNeedsExactlyTwoExpressions() => Assert.Equal(ExitCode.Of(2), Run("a\n", "--equivalent").Code);
}
