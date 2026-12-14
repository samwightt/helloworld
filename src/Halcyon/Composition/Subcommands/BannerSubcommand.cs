using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon banner</c>: draws text as big block letters. The text is the arguments (or the lines of standard input with <c>-</c>);
/// <c>--fill</c> picks the drawing character, <c>--spacing</c> the gap between letters and <c>--width</c> wraps words onto further rows.
/// </summary>
internal sealed class BannerSubcommand : ISubcommand
{
    private const string Fill = "--fill";
    private const string Spacing = "--spacing";
    private const string Width = "--width";

    /// <inheritdoc />
    public string Name => "banner";

    /// <inheritdoc />
    public string Summary => "Draw text as big block letters (letters, digits and !?.-), with --fill, --spacing and --width.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon banner (<text>... | -) [{Fill} <char>] [{Spacing} <n>] [{Width} <columns>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Fill, Spacing, Width], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the text to draw, or - to read it from standard input.");
        }

        if (!parsed.TryGetBoundedNumber(Spacing, 0, BlockLetters.MostSpacing, 1, out var spacing, out problem)
            || !parsed.TryGetBoundedNumber(Width, 1, 1000, 0, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var fill = '#';
        if (parsed.TryGet(Fill, out var fillText))
        {
            if (fillText.Length != 1 || char.IsWhiteSpace(fillText[0]) || char.IsControl(fillText[0]))
            {
                return SubcommandCatalog.Refuse(this, io, $"{Fill} needs one visible character, not '{fillText}'.");
            }

            fill = fillText[0];
        }

        var lines = parsed.Positionals is ["-"]
            ? io.Context.Input.ReadToEnd().Replace("\r\n", "\n").Split('\n').Where(line => line.Trim().Length > 0).ToArray()
            : [string.Join(' ', parsed.Positionals)];

        try
        {
            io.Out.WriteLine(string.Join("\n\n", lines.Select(line => BlockLetters.Draw(line, fill, spacing, width))));
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
