using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon epidemic</c>: simulates an SIR epidemic and charts the curve, with its peak and herd-immunity threshold.</summary>
internal sealed class EpidemicSubcommand : OptionsSubcommand<(double Beta, double Gamma, double Initial, double Vaccinated, int Days, int Width, int Height, bool Summary)>
{
    private const string Beta = "--beta";
    private const string Gamma = "--gamma";
    private const string Initial = "--initial";
    private const string Vaccinated = "--vaccinated";
    private const string Days = "--days";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string SummaryOnly = "--summary";

    /// <inheritdoc />
    public override string Name => "epidemic";

    /// <inheritdoc />
    public override string Summary => "Simulate an SIR epidemic: chart who is susceptible, infected and recovered, and report the peak.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon epidemic [{Beta} <n>] [{Gamma} <n>] [{Initial} <0-1>] [{Vaccinated} <0-1>] [{Days} <n>] [{Width} <n>] [{Height} <n>] [{SummaryOnly}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Beta, Gamma, Initial, Vaccinated, Days, Width, Height];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [SummaryOnly];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Beta, double Gamma, double Initial, double Vaccinated, int Days, int Width, int Height, bool Summary) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Beta, 0.001, 100, 0.4, out var beta, out problem)
            || !parsed.TryGetBoundedDouble(Gamma, 0.001, 100, 0.1, out var gamma, out problem)
            || !parsed.TryGetBoundedDouble(Initial, 1e-9, 0.999, 0.001, out var initial, out problem)
            || !parsed.TryGetBoundedDouble(Vaccinated, 0, 0.999, 0, out var vaccinated, out problem)
            || !parsed.TryGetBoundedNumber(Days, 1, EpidemicModel.MostDays, 160, out var days, out problem)
            || !parsed.TryGetBoundedNumber(Width, EpidemicModel.LeastSide, EpidemicModel.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, EpidemicModel.LeastSide, EpidemicModel.MostSide, 20, out var height, out problem))
        {
            return false;
        }

        if (initial + vaccinated >= 1)
        {
            problem = $"{Initial} and {Vaccinated} together must leave some of the population susceptible.";
            return false;
        }

        options = (beta, gamma, initial, vaccinated, days, width, height, parsed.Has(SummaryOnly));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Beta, double Gamma, double Initial, double Vaccinated, int Days, int Width, int Height, bool Summary) options, SubcommandIo io)
    {
        var model = EpidemicModel.Run(options.Beta, options.Gamma, options.Initial, options.Vaccinated, options.Days);
        if (!options.Summary)
        {
            foreach (var line in model.Render(options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }
        }

        string Percent(double fraction) => (fraction * 100).ToString("0.#", CultureInfo.InvariantCulture) + "%";
        io.Out.WriteLine($"R0 {model.BasicReproduction.ToString("0.##", CultureInfo.InvariantCulture)}; herd immunity at {Percent(model.HerdImmunity)}");
        io.Out.WriteLine($"peak: {Percent(model.PeakInfected)} infected on day {model.PeakDay}");
        io.Out.WriteLine($"infected overall by day {options.Days}: {Percent(model.AttackRate)}");
        return ExitCode.Success;
    }
}
