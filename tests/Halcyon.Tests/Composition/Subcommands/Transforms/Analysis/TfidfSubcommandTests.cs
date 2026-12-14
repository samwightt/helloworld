using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class TfidfSubcommandTests
{
    private const string Lines = "cats purr softly\ndogs bark loudly\nbirds sing sweetly\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new TfidfSubcommand(), args, input);

    [Fact]
    public void ItListsTermsPerLine()
    {
        var (code, output, _) = Run(Lines, "--top", "2");

        Assert.Equal(ExitCode.Success, code);
        var rows = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, rows.Length);
        Assert.StartsWith("2: ", rows[1]);
        Assert.Contains("(", rows[0]);
    }

    [Fact]
    public void ParagraphsGroupByBlankLines()
    {
        var (_, output, _) = Run("alpha beta\ngamma\n\ndelta epsilon\n", "--by", "paragraphs");

        Assert.Equal(2, output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void AQueryRanksTheDocuments()
    {
        var (code, output, _) = Run(Lines, "--query", "dogs", "--top", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("0.577  2: dogs bark loudly" + Environment.NewLine, output);
    }

    [Fact]
    public void LongDocumentsArePreviewedWithAnEllipsis()
    {
        var (_, output, _) = Run(string.Join(' ', Enumerable.Repeat("word", 40)), "--query", "word");

        Assert.Contains("...", output);
    }

    [Fact]
    public void TextWithoutWordsIsRefused()
    {
        var (code, _, error) = Run("   \n ??? \n");

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("words", error);
    }

    [Theory]
    [InlineData("--by", "pages")]
    [InlineData("--top", "0")]
    public void BadInputIsRefused(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Lines, option, value).Code);
}
