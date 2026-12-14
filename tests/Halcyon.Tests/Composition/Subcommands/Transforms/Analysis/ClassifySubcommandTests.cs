using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ClassifySubcommandTests
{
    private const string Data = "spam: win a free prize now\nspam: free money click now\nspam: claim your prize money\nham: meeting at noon tomorrow\nham: lunch with the team today\nham: project meeting notes attached\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ClassifySubcommand(), args, input);

    [Fact]
    public void ItLabelsEachQuestionWithItsConfidence()
    {
        var (code, output, _) = Run(Data + "? free prize inside\n? team meeting at noon\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("free prize inside: spam (90%)", output);
        Assert.Contains("team meeting at noon: ham (96%)", output);
    }

    [Fact]
    public void AllShowsEveryLabel() => Assert.Contains("free prize inside: spam 90%, ham 10%", Run(Data + "? free prize inside\n", "--all").Out);

    [Fact]
    public void ValidateReportsLeaveOneOutAccuracy() => Assert.Contains("leave-one-out accuracy 83.3% on 6 examples, 2 labels", Run(Data, "--validate").Out);

    [Fact]
    public void WithoutQuestionsItSaysWhatItLearned() => Assert.Contains("trained on 6 examples (spam, ham); add '? text' lines to classify", Run(Data).Out);

    [Theory]
    [InlineData("")]
    [InlineData("a: x\n")]
    [InlineData("a: x\nb: y\nnonsense\n")]
    public void BadTrainingIsRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
