using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Spirals;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon spiral</c>: winds the characters of a file or standard input into a square spiral, clockwise or anticlockwise.
/// </summary>
internal sealed class SpiralSubcommand : TextInputSubcommand<(bool Clockwise, char Fill)>
{
    private const string Direction = "--direction";
    private const string Fill = "--fill";

    private static readonly NamedChoices<bool> Directions = new("direction", ("clockwise", true), ("anticlockwise", false));

    /// <inheritdoc />
    public override string Name => "spiral";

    /// <inheritdoc />
    public override string Summary => "Wind text into a square spiral, clockwise or anticlockwise.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon spiral [<file> | -] [{Direction} {Directions.Usage}] [{Fill} <char>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Direction, Fill];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Clockwise, char Fill) options, out string? problem)
    {
        options = default;
        if (!Directions.TryResolve(parsed, Direction, true, out var clockwise, out problem))
        {
            return false;
        }

        var fill = '.';
        if (parsed.TryGet(Fill, out var fillText))
        {
            if (fillText.Length != 1 || char.IsWhiteSpace(fillText[0]) || char.IsControl(fillText[0]))
            {
                problem = $"{Fill} needs one visible character, not '{fillText}'.";
                return false;
            }

            fill = fillText[0];
        }

        options = (clockwise, fill);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Clockwise, char Fill) options, string text, SubcommandIo io)
    {
        foreach (var line in TextSpiral.Wind(text, options.Clockwise, options.Fill))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
