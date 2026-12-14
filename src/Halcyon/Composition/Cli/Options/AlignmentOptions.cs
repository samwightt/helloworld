using Halcyon.Composition.Cli;
using System.Globalization;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that place a line in a width: <c>--align</c>, <c>--width</c> and <c>--fill</c>.</summary>
internal static class AlignmentOptions
{
    /// <summary>Reads the alignment options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="alignment">The alignment to use; <see cref="LineAlignment.None"/> when <c>--align</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the options are valid together: a known alignment, a width from 1 to <see cref="LineAlignment.MostWidth"/> and one printable fill character, the latter two only with <c>--align</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out LineAlignment alignment, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        alignment = LineAlignment.None;
        problem = null;
        var aligned = values.TryGetValue(CommandLine.AlignOption, out var alignName);
        var kind = default(GreetingAlignment);
        if (aligned && !GreetingAlignments.TryFind(alignName!, out kind))
        {
            problem = $"Unknown alignment '{alignName}'. Choose one of: {string.Join(", ", GreetingAlignments.Names)}.";
            return false;
        }

        var fill = ' ';
        if (values.TryGetValue(CommandLine.FillOption, out var typedFill))
        {
            if (!aligned)
            {
                problem = $"{CommandLine.FillOption} needs {CommandLine.AlignOption}, to say which padding to fill.";
                return false;
            }

            if (typedFill.Length != 1 || !CommandLine.CanPrint(typedFill))
            {
                problem = $"{CommandLine.FillOption} needs a single printable character, not '{typedFill}'.";
                return false;
            }

            fill = typedFill[0];
        }

        var width = LineAlignment.DefaultWidth;
        if (values.TryGetValue(CommandLine.WidthOption, out var typedWidth))
        {
            if (!aligned)
            {
                problem = $"{CommandLine.WidthOption} needs {CommandLine.AlignOption}, to say where in that width the line goes.";
                return false;
            }

            if (!int.TryParse(typedWidth, NumberStyles.None, CultureInfo.InvariantCulture, out width)
                || width is < 1 or > LineAlignment.MostWidth)
            {
                problem = $"{CommandLine.WidthOption} needs a whole number from 1 to {LineAlignment.MostWidth}, not '{typedWidth}'.";
                return false;
            }
        }

        if (aligned)
        {
            alignment = new LineAlignment(kind, width, fill);
        }

        return true;
    }
}
