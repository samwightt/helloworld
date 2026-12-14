using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class DigestSubcommandTests
{
    private const string Story = "Cats chase mice. Mice fear cats and cats love mice hunts. The sky was blue.";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Story, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new DigestSubcommand(), args, input, files);

    [Fact]
    public void ItKeepsThreeSentencesAsOneParagraphByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(Story + Environment.NewLine, output);
    }

    [Fact]
    public void SentencesChoosesHowManyToKeep()
    {
        var (_, output, _) = Run(["--sentences", "1"]);

        Assert.Equal("Cats chase mice." + Environment.NewLine, output);
    }

    [Fact]
    public void LinesPutsEachSentenceOnItsOwnLine()
    {
        var (_, output, _) = Run(["--sentences", "2", "--lines"]);

        Assert.Equal(["Cats chase mice.", "Mice fear cats and cats love mice hunts."], output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void ItReadsAFile()
    {
        var (_, output, _) = Run(["notes.txt", "--sentences", "1"], "", new() { ["notes.txt"] = Story });

        Assert.Contains("Cats chase mice.", output);
    }

    [Fact]
    public void EmptyInputPrintsNothing()
    {
        var (code, output, _) = Run([], "");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("", output);
    }

    [Theory]
    [InlineData("--sentences", "0")]
    [InlineData("--sentences", "many")]
    public void ItRefusesABadSentenceCount(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon digest", error);
    }
}
