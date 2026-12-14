using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Grids;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon rotate</c>: flips and turns a block of text (a maze, a spiral, ASCII art) a quarter, half or three-quarter turn.
/// </summary>
internal sealed class RotateSubcommand : ISubcommand
{
    private const string Turn = "--turn";
    private const string Flip = "--flip";

    private static readonly NamedChoices<int> Turns = new("turn", ("0", 0), ("90", 1), ("180", 2), ("270", 3));
    private static readonly NamedChoices<(bool Horizontal, bool Vertical)> Flips =
        new("flip", ("none", (false, false)), ("horizontal", (true, false)), ("vertical", (false, true)), ("both", (true, true)));

    /// <inheritdoc />
    public string Name => "rotate";

    /// <inheritdoc />
    public string Summary => "Turn or flip a block of text, such as a maze or ASCII art.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon rotate [<file> | -] [{Turn} {Turns.Usage}] [{Flip} {Flips.Usage}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Turn, Flip], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Turns.TryResolve(parsed, Turn, 1, out var quarterTurns, out problem)
            || !Flips.TryResolve(parsed, Flip, (false, false), out var flip, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        foreach (var line in TextGrid.Transform(text, quarterTurns, flip.Horizontal, flip.Vertical))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
