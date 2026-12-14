using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon sampsize</c>: works out how many visitors an A/B test needs to detect a given lift, and how long that takes.</summary>
internal sealed class SampsizeSubcommand : OptionsSubcommand<(double Baseline, double Lift, double Alpha, double Power, double? Daily)>
{
    private const string Baseline = "--baseline";
    private const string Lift = "--lift";
    private const string Alpha = "--alpha";
    private const string Power = "--power";
    private const string Daily = "--daily";

    /// <inheritdoc />
    public override string Name => "sampsize";

    /// <inheritdoc />
    public override string Summary => "Plan an A/B test: the visitors needed per group to detect a lift, and how many days it takes.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon sampsize {Baseline} <rate> {Lift} <relative lift> [{Alpha} <0-0.5>] [{Power} <0-1>] [{Daily} <visitors per day>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Baseline, Lift, Alpha, Power, Daily];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Baseline, double Lift, double Alpha, double Power, double? Daily) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Baseline, out _))
        {
            problem = $"Give {Baseline} <rate>, such as {Baseline} 0.1 for a 10% conversion rate.";
            return false;
        }

        if (!parsed.TryGet(Lift, out _))
        {
            problem = $"Give {Lift} <relative lift>, such as {Lift} 0.2 to detect 20% more conversions.";
            return false;
        }

        double? daily = null;
        if (!parsed.TryGetBoundedDouble(Baseline, 0.0001, 0.9999, 0.1, out var baseline, out problem)
            || !parsed.TryGetBoundedDouble(Lift, -0.9999, 1000, 0.2, out var lift, out problem)
            || !parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.4999, 0.05, out var alpha, out problem)
            || !parsed.TryGetBoundedDouble(Power, 0.0002, 0.9999, 0.8, out var power, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Daily, out _))
        {
            if (!parsed.TryGetBoundedDouble(Daily, 1, 1e12, 1, out var perDay, out problem))
            {
                return false;
            }

            daily = perDay;
        }

        options = (baseline, lift, alpha, power, daily);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Baseline, double Lift, double Alpha, double Power, double? Daily) options, SubcommandIo io)
    {
        try
        {
            var perGroup = SampleSizePlanner.PerGroup(options.Baseline, options.Lift, options.Alpha, options.Power);
            var improved = options.Baseline * (1 + options.Lift);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"to detect {options.Baseline * 100:0.##}% -> {improved * 100:0.##}% ({options.Lift * 100:+0.##;-0.##}% lift) with {(1 - options.Alpha) * 100:0.#}% confidence and {options.Power * 100:0.#}% power:"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{perGroup:N0} visitors per group, {2 * perGroup:N0} in total"));
            if (options.Daily is { } daily)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"at {daily:N0} visitors a day split evenly, that takes {Math.Ceiling(2 * perGroup / daily):N0} day(s)"));
            }

            return ExitCode.Success;
        }
        catch (ArgumentOutOfRangeException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
