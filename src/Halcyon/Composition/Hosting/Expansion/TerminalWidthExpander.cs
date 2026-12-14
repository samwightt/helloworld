using System.Globalization;
using Halcyon.Composition.Cli;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--width auto</c> mean "as wide as my terminal": it is replaced by the number in the <c>COLUMNS</c> variable,
/// kept within the widths <c>--width</c> accepts, or by <see cref="LineAlignment.DefaultWidth"/> when the variable is
/// missing or is not a whole number.
/// </summary>
internal sealed class TerminalWidthExpander : IArgumentExpander
{
    /// <summary>The value of <c>--width</c> that asks for the terminal's width.</summary>
    public const string Marker = "auto";

    /// <summary>The variable shells keep the terminal's width in.</summary>
    public const string Variable = "COLUMNS";

    /// <summary>Replaces <c>--width auto</c> with the terminal's width.</summary>
    /// <param name="args">The arguments as the previous step left them.</param>
    /// <param name="context">Gives the environment variables; not read unless <c>--width auto</c> is present.</param>
    /// <returns>The arguments with a number in place of the marker, or the same arguments when there is no marker.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ExpansionResult Expand(IReadOnlyList<string> args, ProcessContext context)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(context);

        var at = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => args[i!.Value] == CommandLine.WidthOption
                && string.Equals(args[i.Value + 1], Marker, StringComparison.OrdinalIgnoreCase));
        if (at is null)
        {
            return ExpansionResult.Of(args);
        }

        var width = int.TryParse(context.Environment(Variable)?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var columns)
            ? Math.Clamp(columns, 1, LineAlignment.MostWidth)
            : LineAlignment.DefaultWidth;

        var expanded = args.ToList();
        expanded[at.Value + 1] = width.ToString(CultureInfo.InvariantCulture);
        return ExpansionResult.Of(expanded);
    }
}
