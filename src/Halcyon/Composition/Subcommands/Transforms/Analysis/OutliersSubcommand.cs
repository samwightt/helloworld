using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon outliers</c>: lists the values of a series that sit far from the rest.</summary>
internal sealed class OutliersSubcommand : TextInputSubcommand<(OutlierMethod Method, double? Threshold)>
{
    private const string Method = "--method";
    private const string Threshold = "--threshold";

    private static readonly NamedChoices<OutlierMethod> Methods = new(
        "method",
        ("tukey", OutlierMethod.Tukey),
        ("zscore", OutlierMethod.ZScore),
        ("mad", OutlierMethod.Mad));

    /// <inheritdoc />
    public override string Name => "outliers";

    /// <inheritdoc />
    public override string Summary => "List the values of a series that sit far from the rest (Tukey fences, z-score or median absolute deviation).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon outliers [<file> | -] [{Method} {Methods.Usage}] [{Threshold} <x>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Threshold];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (OutlierMethod Method, double? Threshold) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, OutlierMethod.Tukey, out var method, out problem)
            || !parsed.TryGetBoundedDouble(Threshold, 0.01, 1000, 0, out var threshold, out problem))
        {
            return false;
        }

        options = (method, threshold == 0 ? null : threshold);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((OutlierMethod Method, double? Threshold) options, string text, SubcommandIo io)
    {
        try
        {
            var values = SeriesFilter.Parse(text);
            var limit = options.Threshold ?? OutlierDetector.DefaultThreshold(options.Method);
            var found = OutlierDetector.Find(values, options.Method, limit);
            foreach (var outlier in found)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"[{outlier.Index}] {outlier.Value:0.###}  ({outlier.Score:+0.##;-0.##} {(options.Method == OutlierMethod.Tukey ? "IQR beyond the fence" : "deviations")})"));
            }

            io.Out.WriteLine(found.Count == 0 ? $"no outliers in {values.Count} values" : $"{found.Count} outlier{(found.Count == 1 ? string.Empty : "s")} in {values.Count} values");
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
