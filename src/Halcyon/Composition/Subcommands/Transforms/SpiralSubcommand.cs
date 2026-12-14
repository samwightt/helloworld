using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Spirals;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon spiral</c>: winds the characters of a file or standard input into a square spiral, clockwise or anticlockwise.
/// </summary>
internal sealed class SpiralSubcommand : ISubcommand
{
    private const string Direction = "--direction";
    private const string Fill = "--fill";

    private static readonly NamedChoices<bool> Directions = new("direction", ("clockwise", true), ("anticlockwise", false));

    /// <inheritdoc />
    public string Name => "spiral";

    /// <inheritdoc />
    public string Summary => "Wind text into a square spiral, clockwise or anticlockwise.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon spiral [<file> | -] [{Direction} {Directions.Usage}] [{Fill} <char>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Direction, Fill], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Directions.TryResolve(parsed, Direction, true, out var clockwise, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var fill = '.';
        if (parsed.TryGet(Fill, out var fillText))
        {
            if (fillText.Length != 1 || char.IsWhiteSpace(fillText[0]) || char.IsControl(fillText[0]))
            {
                return SubcommandCatalog.Refuse(this, io, $"{Fill} needs one visible character, not '{fillText}'.");
            }

            fill = fillText[0];
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        foreach (var line in TextSpiral.Wind(text, clockwise, fill))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
