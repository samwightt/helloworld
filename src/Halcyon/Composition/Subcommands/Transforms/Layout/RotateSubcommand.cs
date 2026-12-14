using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Grids;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon rotate</c>: flips and turns a block of text (a maze, a spiral, ASCII art) a quarter, half or three-quarter turn.
/// </summary>
internal sealed class RotateSubcommand : TextInputSubcommand<(int QuarterTurns, bool FlipHorizontal, bool FlipVertical)>
{
    private const string Turn = "--turn";
    private const string Flip = "--flip";

    private static readonly NamedChoices<int> Turns = new("turn", ("0", 0), ("90", 1), ("180", 2), ("270", 3));
    private static readonly NamedChoices<(bool Horizontal, bool Vertical)> Flips =
        new("flip", ("none", (false, false)), ("horizontal", (true, false)), ("vertical", (false, true)), ("both", (true, true)));

    /// <inheritdoc />
    public override string Name => "rotate";

    /// <inheritdoc />
    public override string Summary => "Turn or flip a block of text, such as a maze or ASCII art.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon rotate [<file> | -] [{Turn} {Turns.Usage}] [{Flip} {Flips.Usage}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Turn, Flip];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int QuarterTurns, bool FlipHorizontal, bool FlipVertical) options, out string? problem)
    {
        options = default;
        if (!Turns.TryResolve(parsed, Turn, 1, out var quarterTurns, out problem)
            || !Flips.TryResolve(parsed, Flip, (false, false), out var flip, out problem))
        {
            return false;
        }

        options = (quarterTurns, flip.Horizontal, flip.Vertical);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int QuarterTurns, bool FlipHorizontal, bool FlipVertical) options, string text, SubcommandIo io)
    {
        foreach (var line in TextGrid.Transform(text, options.QuarterTurns, options.FlipHorizontal, options.FlipVertical))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
