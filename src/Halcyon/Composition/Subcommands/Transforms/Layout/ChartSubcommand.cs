using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon chart</c>: draws numbers from a file or standard input (one per line, optionally <c>label number</c>) as text bars or a sparkline.
/// </summary>
internal sealed class ChartSubcommand : ISubcommand
{
    private const string Style = "--style";
    private static readonly NamedChoices<string> Styles = NamedChoices.Of("style", "bars", "spark");
    private const string Width = "--width";
    private const string Fill = "--fill";
    private const int DefaultWidth = 40;

    /// <inheritdoc />
    public string Name => "chart";

    /// <inheritdoc />
    public string Summary => "Draw numbers (one per line, or 'label number') as text bars or a sparkline.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon chart [<file> | -] [{Style} bars|spark] [{Width} <columns>] [{Fill} <char>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Style, Width, Fill], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Styles.TryResolve(parsed, Style, "bars", out var style, out problem))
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

        if (!parsed.TryGetBoundedNumber(Width, TextChart.LeastWidth, TextChart.MostWidth, DefaultWidth, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            var points = DataPoints.Parse(text);
            io.Out.WriteLine(style == "spark" ? TextChart.Sparkline(points) : TextChart.Bars(points, width, fill));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon chart: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
