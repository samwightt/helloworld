using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Markdown;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary><c>halcyon markdown</c>: converts a Markdown document from a file or standard input to HTML or readable plain text.</summary>
internal sealed class MarkdownSubcommand : TextInputSubcommand<IMarkdownRenderer>
{
    private const string To = "--to";

    private static readonly NamedChoices<IMarkdownRenderer> Formats = new(
        "format",
        ("html", new HtmlMarkdownRenderer()), ("text", new PlainMarkdownRenderer()));

    /// <inheritdoc />
    public override string Name => "markdown";

    /// <inheritdoc />
    public override string Summary => "Convert Markdown to HTML or plain text.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon markdown [<file> | -] [{To} {Formats.Usage}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [To];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out IMarkdownRenderer options, out string? problem)
    {
        options = default!;
        if (!Formats.TryResolve(parsed, To, new HtmlMarkdownRenderer(), out var renderer, out problem))
        {
            return false;
        }

        options = renderer;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(IMarkdownRenderer options, string text, SubcommandIo io)
    {
        var converted = MarkdownConverter.Convert(text, options);
        if (converted.Length > 0)
        {
            io.Out.WriteLine(converted);
        }

        return ExitCode.Success;
    }
}
