using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon percentile</c>: looks up the value at given percentiles of a series, or the percentile that given values fall at.</summary>
internal sealed class PercentileSubcommand : TextInputSubcommand<(IReadOnlyList<double> Shares, IReadOnlyList<double> Values)>
{
    private const string At = "--at";
    private const string Of = "--of";

    private static readonly double[] DefaultShares = [0, 0.25, 0.5, 0.75, 0.9, 0.95, 0.99, 1];

    /// <inheritdoc />
    public override string Name => "percentile";

    /// <inheritdoc />
    public override string Summary => "Find the value at a percentile of a series, or the percentile of a value.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon percentile [<file> | -] [{At} <0-100>]... [{Of} <value>]...   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [At, Of];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (IReadOnlyList<double> Shares, IReadOnlyList<double> Values) options, out string? problem)
    {
        options = default;
        var shares = new List<double>();
        foreach (var text in parsed.GetAll(At))
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var percent) || !(percent >= 0 && percent <= 100))
            {
                problem = $"{At} must be a percentage from 0 to 100, not '{text}'.";
                return false;
            }

            shares.Add(percent / 100);
        }

        var values = new List<double>();
        foreach (var text in parsed.GetAll(Of))
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
            {
                problem = $"{Of} must be a number, not '{text}'.";
                return false;
            }

            values.Add(value);
        }

        problem = null;
        options = (shares.Count == 0 && values.Count == 0 ? DefaultShares : shares, values);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((IReadOnlyList<double> Shares, IReadOnlyList<double> Values) options, string text, SubcommandIo io)
    {
        try
        {
            var distribution = EmpiricalDistribution.Of(SeriesFilter.Parse(text));
            foreach (var share in options.Shares)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{share * 100:0.##}th percentile: {distribution.Quantile(share):0.####}"));
            }

            foreach (var value in options.Values)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{value:0.####} is at the {distribution.Rank(value) * 100:0.##}th percentile"));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
