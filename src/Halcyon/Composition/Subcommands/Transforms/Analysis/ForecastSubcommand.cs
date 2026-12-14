using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon forecast</c>: extends a series of numbers with Holt–Winters exponential smoothing, with an optional repeating season.</summary>
internal sealed class ForecastSubcommand : TextInputSubcommand<(int Ahead, int? Period, double? Alpha, double? Beta, double? Gamma)>
{
    private const string Ahead = "--ahead";
    private const string Period = "--period";
    private const string Alpha = "--alpha";
    private const string Beta = "--beta";
    private const string Gamma = "--gamma";

    /// <inheritdoc />
    public override string Name => "forecast";

    /// <inheritdoc />
    public override string Summary => "Extend a series of numbers with trend and seasonal exponential smoothing (Holt-Winters).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon forecast [<file> | -] [{Ahead} <1-{HoltWintersForecast.MostAhead}>] [{Period} <n>] [{Alpha} <0-1>] [{Beta} <0-1>] [{Gamma} <0-1>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Ahead, Period, Alpha, Beta, Gamma];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Ahead, int? Period, double? Alpha, double? Beta, double? Gamma) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Ahead, 1, HoltWintersForecast.MostAhead, 5, out var ahead, out problem)
            || !parsed.TryGetNumber(Period, out var period, out problem)
            || !TryFactor(parsed, Alpha, out var alpha, out problem)
            || !TryFactor(parsed, Beta, out var beta, out problem)
            || !TryFactor(parsed, Gamma, out var gamma, out problem))
        {
            return false;
        }

        options = (ahead, period, alpha, beta, gamma);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Ahead, int? Period, double? Alpha, double? Beta, double? Gamma) options, string text, SubcommandIo io)
    {
        try
        {
            var forecast = HoltWintersForecast.Of(SeriesFilter.Parse(text), options.Ahead, options.Period, options.Alpha, options.Beta, options.Gamma);
            var factors = string.Create(CultureInfo.InvariantCulture, $"alpha {forecast.Alpha:0.##}, beta {forecast.Beta:0.##}");
            var season = forecast.Gamma is { } gamma ? string.Create(CultureInfo.InvariantCulture, $", gamma {gamma:0.##}") : string.Empty;
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{factors}{season}; one-step error (rmse) {forecast.Rmse:0.###}"));
            for (var i = 0; i < forecast.Values.Count; i++)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"+{i + 1,-4} {forecast.Values[i]:0.###}"));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static bool TryFactor(SubcommandArguments parsed, string option, out double? factor, out string? problem)
    {
        factor = null;
        if (!parsed.TryGetBoundedDouble(option, 0.01, 1, 0, out var value, out problem))
        {
            return false;
        }

        factor = value == 0 ? null : value;
        return true;
    }
}
