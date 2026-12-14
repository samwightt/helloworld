using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon filter</c>: smooths, differences, accumulates or rescales a series of numbers read from a file or standard input.</summary>
internal sealed class FilterSubcommand : TextInputSubcommand<(FilterMethod Method, int Window, double Alpha, int Digits)>
{
    private const string Method = "--method";
    private const string Window = "--window";
    private const string Alpha = "--alpha";
    private const string Digits = "--digits";

    private static readonly NamedChoices<FilterMethod> Methods = new(
        "method",
        ("average", FilterMethod.MovingAverage),
        ("median", FilterMethod.MovingMedian),
        ("exponential", FilterMethod.Exponential),
        ("diff", FilterMethod.Difference),
        ("sum", FilterMethod.CumulativeSum),
        ("zscore", FilterMethod.ZScore),
        ("minmax", FilterMethod.MinMax));

    /// <inheritdoc />
    public override string Name => "filter";

    /// <inheritdoc />
    public override string Summary => "Smooth, difference, accumulate or rescale a series of numbers (moving average/median, exponential, diff, sum, zscore, minmax).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon filter [<file> | -] {Method} {Methods.Usage} [{Window} <n>] [{Alpha} <0-1>] [{Digits} <n>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Window, Alpha, Digits];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (FilterMethod Method, int Window, double Alpha, int Digits) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, FilterMethod.MovingAverage, out var method, out problem)
            || !parsed.TryGetBoundedNumber(Window, 1, SeriesFilter.MostWindow, 5, out var window, out problem)
            || !parsed.TryGetBoundedDouble(Alpha, 0.000001, 1, 0.3, out var alpha, out problem)
            || !parsed.TryGetBoundedNumber(Digits, 1, 15, 6, out var digits, out problem))
        {
            return false;
        }

        options = (method, window, alpha, digits);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((FilterMethod Method, int Window, double Alpha, int Digits) options, string text, SubcommandIo io)
    {
        try
        {
            foreach (var value in SeriesFilter.Apply(SeriesFilter.Parse(text), options.Method, options.Window, options.Alpha))
            {
                io.Out.WriteLine((Math.Round(value, 12) + 0.0).ToString("G" + options.Digits, CultureInfo.InvariantCulture));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
