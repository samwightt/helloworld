using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon changepoint</c>: finds where the level of a series of numbers shifts and reports each steady stretch.</summary>
internal sealed class ChangepointSubcommand : TextInputSubcommand<(int MinSize, double Sensitivity)>
{
    private const string MinSize = "--min-size";
    private const string Sensitivity = "--sensitivity";

    /// <inheritdoc />
    public override string Name => "changepoint";

    /// <inheritdoc />
    public override string Summary => "Find where the level of a series of numbers shifts and report each steady stretch.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon changepoint [<file> | -] [{MinSize} <n>] [{Sensitivity} <x>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [MinSize, Sensitivity];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int MinSize, double Sensitivity) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(MinSize, ChangePointDetector.LeastSegment, 10_000, 3, out var minSize, out problem)
            || !parsed.TryGetBoundedDouble(Sensitivity, 0.01, 100, 1, out var sensitivity, out problem))
        {
            return false;
        }

        options = (minSize, sensitivity);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int MinSize, double Sensitivity) options, string text, SubcommandIo io)
    {
        try
        {
            var values = SeriesFilter.Parse(text);
            var segments = ChangePointDetector.Detect(values, options.MinSize, options.Sensitivity);
            foreach (var segment in segments)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{segment.Start}..{segment.Start + segment.Length - 1}  mean {segment.Mean:0.###}  ({segment.Length} values)"));
            }

            io.Out.WriteLine(segments.Count == 1 ? "no change found" : $"{segments.Count - 1} change{(segments.Count == 2 ? "" : "s")} at {string.Join(", ", segments.Skip(1).Select(s => s.Start))}");
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
