using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class KwicSubcommandTests
{
    private const string Text = "The cat sat on the mat.\nA cat is a cat; the Cat purrs. Concatenate!\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new KwicSubcommand(), args, input, files);

    [Fact]
    public void ItListsEachOccurrenceWithItsContext()
    {
        var (code, output, _) = Run(["--word", "cat", "--width", "15", "--ignore-case"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("           The cat sat on the mat\n on the mat. A cat is a cat; the\nat. A cat is a cat; the Cat purrs\n is a cat; the Cat purrs. Concate\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal(ExitCode.Success, Run(["--word", "mat", "notes.txt"], files: new() { ["notes.txt"] = "on the mat" }).Code);

    [Fact]
    public void NoOccurrencesExitsWithFailure()
    {
        var (code, output, _) = Run(["--word", "dog"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("", output);
    }

    [Theory]
    [InlineData]
    [InlineData("--word", "two words")]
    [InlineData("--word", "cat", "--width", "-1")]
    [InlineData("--word", "cat", "--width", "999")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
