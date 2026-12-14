using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SimhashSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new SimhashSubcommand(), args, input);

    private const string Documents =
        "the quick brown fox jumps over the lazy dog while the sun sets slowly behind the old stone bridge\n" +
        "The quick brown fox jumps over the lazy dog, while the sun sets slowly behind the old stone bridge!\n" +
        "quarterly revenue exceeded projections as cloud subscriptions grew faster than analysts had expected\n";

    [Fact]
    public void ItFingerprintsEachLineAndFindsTheDuplicate()
    {
        var (code, output, _) = Run(Documents);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(5, lines.Length);
        Assert.Matches(@"^  1  [0-9a-f]{16}  the quick brown fox", lines[0]);
        Assert.Equal("lines 1 and 2: 0 bits apart (100% alike)", lines[3]);
        Assert.Equal("1 near-duplicate pair", lines[4]);
    }

    [Fact]
    public void ANarrowThresholdFindsNothing() => Assert.EndsWith("no pairs within 0 bits" + Environment.NewLine, Run("alpha beta gamma delta\nquarterly revenue exceeded projections", "--within", "0").Out);

    [Fact]
    public void BlankLinesAreSkipped() =>
        Assert.Equal(2, Run("one two three\n\n\nfour five six\n", "--within", "0").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Count(l => char.IsDigit(l.TrimStart()[0])));

    [Fact]
    public void NoLinesExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("\n\n").Code);

    [Theory]
    [InlineData("--shingle", "0")]
    [InlineData("--shingle", "7")]
    [InlineData("--within", "65")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Documents, option, value).Code);
}
