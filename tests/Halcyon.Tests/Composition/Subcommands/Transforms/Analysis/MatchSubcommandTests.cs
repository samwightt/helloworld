using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class MatchSubcommandTests
{
    private const string Classic = "Ann: X > Y > Z\nBob: Y > X > Z\nCy: X > Y > Z\n\nX: Bob > Ann > Cy\nY: Ann > Bob > Cy\nZ: Ann > Bob > Cy\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new MatchSubcommand(), args, input);

    [Fact]
    public void ItPairsThePeopleAndAveragesTheRanks()
    {
        var (code, output, _) = Run(Classic);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("Ann - X (choice 1 of theirs, choice 2 of X's)", output);
        Assert.Contains("average rank: first group 1.67, second group 2.33; first group proposed", output);
    }

    [Fact]
    public void TheOtherGroupCanPropose() => Assert.Contains("Ann - Y (choice 2 of theirs", Run(Classic, "--second-proposes").Out);

    [Fact]
    public void CheckConfirmsStability() => Assert.Contains("stable: no pair would both prefer each other", Run(Classic, "--check").Out);

    [Theory]
    [InlineData("")]
    [InlineData("a: x\n")]
    [InlineData("a: y\n\nx: a\n")]
    public void BadInputIsRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
