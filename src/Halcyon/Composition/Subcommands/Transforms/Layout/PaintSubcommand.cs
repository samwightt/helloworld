using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Painting;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon paint</c>: colours a file or standard input with a smooth sweep of terminal colours, or strips the colour codes out again with <c>--strip</c>.
/// Honours <c>NO_COLOR</c>: when that variable is set, text is passed through uncoloured.
/// </summary>
internal sealed class PaintSubcommand : TextInputSubcommand<(PaintScheme Scheme, PaintUnit Unit, bool Strip)>
{
    private const string Scheme = "--scheme";
    private const string By = "--by";
    private const string Strip = "--strip";

    private static readonly NamedChoices<PaintScheme> Schemes =
        new("scheme", ("rainbow", PaintScheme.Rainbow), ("fire", PaintScheme.Fire), ("ocean", PaintScheme.Ocean), ("forest", PaintScheme.Forest));

    private static readonly NamedChoices<PaintUnit> Units = new("unit", ("characters", PaintUnit.Characters), ("words", PaintUnit.Words), ("lines", PaintUnit.Lines));

    /// <inheritdoc />
    public override string Name => "paint";

    /// <inheritdoc />
    public override string Summary => "Colour text with a smooth sweep of terminal colours (or strip colour codes).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon paint [<file> | -] [{Scheme} {Schemes.Usage}] [{By} {Units.Usage}] [{Strip}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Scheme, By];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Strip];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (PaintScheme Scheme, PaintUnit Unit, bool Strip) options, out string? problem)
    {
        options = default;
        if (!Schemes.TryResolve(parsed, Scheme, PaintScheme.Rainbow, out var scheme, out problem)
            || !Units.TryResolve(parsed, By, PaintUnit.Characters, out var unit, out problem))
        {
            return false;
        }

        options = (scheme, unit, parsed.Has(Strip));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((PaintScheme Scheme, PaintUnit Unit, bool Strip) options, string text, SubcommandIo io)
    {
        if (options.Strip)
        {
            io.Out.Write(TextPainter.Strip(text));
        }
        else if (string.IsNullOrEmpty(io.Context.Environment("NO_COLOR")))
        {
            io.Out.Write(TextPainter.Paint(text, options.Scheme, options.Unit));
        }
        else
        {
            io.Out.Write(text);
        }

        return ExitCode.Success;
    }
}
