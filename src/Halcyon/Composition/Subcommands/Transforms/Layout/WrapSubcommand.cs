using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Wrapping;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon wrap</c>: reflows a file or standard input to a width, aligning the lines left, right, centred or justified.
/// </summary>
internal sealed class WrapSubcommand : TextInputSubcommand<(int Width, TextAlignment Alignment)>
{
    private const string Width = "--width";
    private const string Align = "--align";

    private static readonly NamedChoices<TextAlignment> Alignments =
        new("alignment", ("left", TextAlignment.Left), ("right", TextAlignment.Right), ("center", TextAlignment.Center), ("justify", TextAlignment.Justify));

    /// <inheritdoc />
    public override string Name => "wrap";

    /// <inheritdoc />
    public override string Summary => "Reflow text to a width, aligned left, right, centred or justified.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon wrap [<file> | -] [{Width} <columns>] [{Align} {Alignments.Usage}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Align];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, TextAlignment Alignment) options, out string? problem)
    {
        options = default;
        if (!Alignments.TryResolve(parsed, Align, TextAlignment.Left, out var alignment, out problem)
            || !parsed.TryGetBoundedNumber(Width, 1, 1000, 72, out var width, out problem))
        {
            return false;
        }

        options = (width, alignment);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, TextAlignment Alignment) options, string text, SubcommandIo io)
    {
        foreach (var line in TextWrapper.Wrap(text, options.Width, options.Alignment))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
