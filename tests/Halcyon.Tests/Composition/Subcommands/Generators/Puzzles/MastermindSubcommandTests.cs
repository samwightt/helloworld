using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class MastermindSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new MastermindSubcommand(), args);

    [Fact]
    public void ItPrintsASeededSecretDeterministically()
    {
        var first = Run("--seed", "5");
        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--seed", "5").Out);
        Assert.Equal(4 + Environment.NewLine.Length, first.Out.Length);
    }

    [Fact]
    public void GuessesAreScoredAgainstTheSecret()
    {
        var (code, output, _) = Run("--secret", "abcd", "--guess", "AABB", "--guess", "dcba");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("AABB  1 exact, 1 misplaced\nDCBA  0 exact, 4 misplaced\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void SolveShowsEveryTurn()
    {
        var (code, output, _) = Run("--secret", "AB", "--colors", "2", "--length", "2", "--solve");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("1: AB  2 exact, 0 misplaced", output);
        Assert.Contains("solved in 1 guess", output);
    }

    [Theory]
    [InlineData("--secret", "ABCG")]
    [InlineData("--guess", "AB")]
    [InlineData("--colors", "9")]
    [InlineData("--length", "1")]
    public void BadInputIsRefused(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void SecretCannotBeCombinedWithSeed() => Assert.Equal(ExitCode.Of(2), Run("--secret", "ABCD", "--seed", "1").Code);
}
