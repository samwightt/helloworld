using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Framing;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon frame</c>: draws a border around a file or standard input, with optional padding and a title in the top edge.
/// </summary>
internal sealed class FrameSubcommand : TextInputSubcommand<(FrameStyle Style, int Padding, string? Title)>
{
    private const string Style = "--style";
    private const string Padding = "--padding";
    private const string Title = "--title";

    private static readonly NamedChoices<FrameStyle> Styles =
        new("style", ("ascii", FrameStyle.Ascii), ("single", FrameStyle.Single), ("double", FrameStyle.Double), ("round", FrameStyle.Round));

    /// <inheritdoc />
    public override string Name => "frame";

    /// <inheritdoc />
    public override string Summary => "Draw a border around text, with padding and an optional title.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon frame [<file> | -] [{Style} {Styles.Usage}] [{Padding} <n>] [{Title} <text>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Style, Padding, Title];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (FrameStyle Style, int Padding, string? Title) options, out string? problem)
    {
        options = default;
        if (!Styles.TryResolve(parsed, Style, FrameStyle.Single, out var style, out problem)
            || !parsed.TryGetBoundedNumber(Padding, 0, 20, 1, out var padding, out problem))
        {
            return false;
        }

        options = (style, padding, parsed.TryGet(Title, out var title) ? title : null);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((FrameStyle Style, int Padding, string? Title) options, string text, SubcommandIo io)
    {
        foreach (var line in TextFrame.Draw(text, options.Style, options.Padding, options.Title))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
