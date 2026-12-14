using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon kuramoto</c>: lets a crowd of oscillators with different natural frequencies synchronise, or sweeps the coupling to show the phase transition.</summary>
internal sealed class KuramotoSubcommand : OptionsSubcommand<(int Count, double Coupling, double Spread, double Time, bool Sweep, int Seed)>
{
    private const string Count = "--oscillators";
    private const string Coupling = "--coupling";
    private const string Spread = "--spread";
    private const string Time = "--time";
    private const string Sweep = "--sweep";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "kuramoto";

    /// <inheritdoc />
    public override string Summary => "Watch coupled oscillators synchronise like fireflies, or sweep the coupling to see the phase transition.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon kuramoto [{Count} <n>] [{Coupling} <k>] [{Spread} <sigma>] [{Time} <t>] [{Sweep}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Count, Coupling, Spread, Time, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Sweep];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Count, double Coupling, double Spread, double Time, bool Sweep, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Count, KuramotoModel.LeastOscillators, KuramotoModel.MostOscillators, 300, out var count, out problem)
            || !parsed.TryGetBoundedDouble(Coupling, 0, 20, 3, out var coupling, out problem)
            || !parsed.TryGetBoundedDouble(Spread, 0, 10, 1, out var spread, out problem)
            || !parsed.TryGetBoundedDouble(Time, 1, KuramotoModel.MostDuration, 40, out var time, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (count, coupling, spread, time, parsed.Has(Sweep), seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Count, double Coupling, double Spread, double Time, bool Sweep, int Seed) options, SubcommandIo io)
    {
        var critical = KuramotoModel.CriticalCoupling(options.Spread);
        if (options.Sweep)
        {
            var couplings = Enumerable.Range(0, 11).Select(i => critical * i / 5).ToList();
            var orders = KuramotoModel.Sweep(options.Count, options.Spread, couplings, options.Time, options.Seed);
            var points = couplings.Select((k, i) => new DataPoint(string.Create(CultureInfo.InvariantCulture, $"K {k:0.00}"), Math.Round(orders[i], 2))).ToList();
            io.Out.WriteLine(TextChart.Bars(points, 40, '#'));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"order parameter r against coupling K; the critical coupling is {critical:0.00}"));
            return ExitCode.Success;
        }

        var model = KuramotoModel.Create(options.Count, options.Spread, new Random(options.Seed));
        var history = model.Run(options.Coupling, options.Time);
        var samples = Enumerable.Range(0, Math.Min(60, history.Count)).Select(i => new DataPoint(string.Empty, history[i * history.Count / Math.Min(60, history.Count)])).ToList();
        io.Out.WriteLine("r over time: " + TextChart.Sparkline(samples));
        io.Out.WriteLine(model.RenderPhases(12, 40));
        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Count} oscillators, coupling {options.Coupling:0.##} (critical {critical:0.00}): final order r = {model.Order:0.00}"));
        return ExitCode.Success;
    }
}
