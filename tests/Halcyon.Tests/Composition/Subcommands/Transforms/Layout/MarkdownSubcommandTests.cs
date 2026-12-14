using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class MarkdownSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "# Hi\n\nsome **text**\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new MarkdownSubcommand(), args, input, files);

    [Fact]
    public void ItConvertsToHtmlByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("<h1>Hi</h1>\n\n<p>some <strong>text</strong></p>" + Environment.NewLine, output);
    }

    [Fact]
    public void ToTextProducesPlainText() =>
        Assert.Equal("Hi\n==\n\nsome text" + Environment.NewLine, Run(["--to", "text"]).Out);

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal("<p>x</p>" + Environment.NewLine, Run(["doc.md"], "", new() { ["doc.md"] = "x" }).Out);

    [Fact]
    public void EmptyInputPrintsNothing() => Assert.Equal("", Run([], "").Out);

    [Fact]
    public void ItRefusesAnUnknownFormat()
    {
        var (code, _, error) = Run(["--to", "pdf"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon markdown", error);
    }
}
