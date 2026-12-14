using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class Id3SubcommandTests
{
    private const string Golf = "outlook,humidity,wind,play\nsunny,high,weak,no\nsunny,high,strong,no\novercast,high,weak,yes\nrain,high,weak,yes\nrain,normal,weak,yes\nrain,normal,strong,no\novercast,normal,strong,yes\nsunny,high,weak,no\nsunny,normal,weak,yes\nrain,normal,weak,yes\nsunny,normal,strong,yes\novercast,high,strong,yes\novercast,normal,weak,yes\nrain,high,strong,no\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new Id3Subcommand(), args, input);

    [Fact]
    public void ItDrawsTheTreeAndClassifiesTheQuestions()
    {
        var (code, output, _) = Run(Golf + "? sunny normal weak\n? rain high strong\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("outlook?", output);
        Assert.Contains("  sunny -> humidity?", output);
        Assert.Contains("5 leaves, depth 2, 100% of the training rows labelled correctly", output);
        Assert.Contains("sunny normal weak -> yes", output);
        Assert.Contains("rain high strong -> no", output);
    }

    [Fact]
    public void AnswersOnlySkipsTheTree()
    {
        var output = Run(Golf + "? sunny normal weak\n", "--answers-only").Out;

        Assert.DoesNotContain("outlook?", output);
        Assert.Equal("sunny normal weak -> yes", output.Trim());
    }

    [Theory]
    [InlineData("")]
    [InlineData("a,out\n")]
    [InlineData("a,out\nx\n")]
    public void BadTablesAreRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
