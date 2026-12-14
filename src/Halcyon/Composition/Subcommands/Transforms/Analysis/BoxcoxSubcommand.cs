using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon boxcox</c>: finds (or applies) the power transform that makes positive, skewed data most normal.</summary>
internal sealed class BoxcoxSubcommand : TextInputSubcommand<(double Lambda, bool Values)>
{
    private const string Lambda = "--lambda";
    private const string Values = "--values";

    /// <inheritdoc />
    public override string Name => "boxcox";

    /// <inheritdoc />
    public override string Summary => "Find the power transform (log, square root, ...) that makes skewed positive data most normal.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon boxcox [<file> | -] [{Lambda} <power>] [{Values}]   (at least 8 positive numbers, or 3 with --values)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Lambda];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Values];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Lambda, bool Values) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Lambda, BoxCoxTransform.LeastLambda, BoxCoxTransform.MostLambda, double.NaN, out var lambda, out problem))
        {
            return false;
        }

        options = (lambda, parsed.Has(Values));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Lambda, bool Values) options, string text, SubcommandIo io)
    {
        try
        {
            var values = SeriesFilter.Parse(text);
            var transform = double.IsNaN(options.Lambda) ? BoxCoxTransform.Fit(values) : BoxCoxTransform.With(options.Lambda);
            var after = transform.Transform(values);
            if (options.Values)
            {
                foreach (var value in after)
                {
                    io.Out.WriteLine(value.ToString("0.######", CultureInfo.InvariantCulture));
                }

                return ExitCode.Success;
            }

            var before = NormalityTest.Jarque(values);
            var result = NormalityTest.Jarque(after);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"lambda {transform.Lambda:0.###}: {transform.Describe()}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"skewness {before.Skewness:0.###} -> {result.Skewness:0.###}; normality p = {before.PValue:0.####} -> {result.PValue:0.####}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
