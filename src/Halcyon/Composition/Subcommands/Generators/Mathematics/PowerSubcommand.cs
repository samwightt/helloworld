using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon power</c>: plans a t-test, giving the sample size needed to detect an effect or the chance a given sample size detects it.</summary>
internal sealed class PowerSubcommand : OptionsSubcommand<(double Effect, double Alpha, double Power, int? N, bool OneSample)>
{
    private const string Effect = "--effect";
    private const string Alpha = "--alpha";
    private const string PowerOption = "--power";
    private const string N = "--n";
    private const string OneSample = "--one-sample";

    /// <inheritdoc />
    public override string Name => "power";

    /// <inheritdoc />
    public override string Summary => "Plan a t-test: the sample size needed to detect an effect, or the power of a given size.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon power {Effect} <d> [{Alpha} <0-1>] [{PowerOption} <0-1> | {N} <per-group>] [{OneSample}]   (d is Cohen's d: the difference in standard deviations)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Effect, Alpha, PowerOption, N];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [OneSample];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Effect, double Alpha, double Power, int? N, bool OneSample) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Effect, out _))
        {
            problem = $"{Effect} is required: the effect size as Cohen's d, such as 0.5.";
            return false;
        }

        if (parsed.TryGet(N, out _) && parsed.TryGet(PowerOption, out _))
        {
            problem = $"Give {PowerOption} to find a sample size or {N} to find a power, not both.";
            return false;
        }

        if (!parsed.TryGetBoundedDouble(Effect, 0.001, 10, 0, out var effect, out problem)
            || !parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out var alpha, out problem)
            || !parsed.TryGetBoundedDouble(PowerOption, 0.1, 0.9999, 0.8, out var power, out problem)
            || !parsed.TryGetBoundedNumber(N, 0, TTestPower.MostPerGroup, 0, out var n, out problem))
        {
            return false;
        }

        if (n == 1)
        {
            problem = $"{N} must be at least 2.";
            return false;
        }

        options = (effect, alpha, power, n == 0 ? null : n, parsed.Has(OneSample));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Effect, double Alpha, double Power, int? N, bool OneSample) options, SubcommandIo io)
    {
        try
        {
            var kind = options.OneSample ? "one-sample (or paired)" : "two-sample";
            if (options.N is { } n)
            {
                var power = TTestPower.Power(n, options.Effect, options.Alpha, !options.OneSample);
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"a {kind} t-test with {n} {(options.OneSample ? "values" : "per group")} detects d = {options.Effect:0.###} at alpha {options.Alpha} with power {power * 100:0.#}%"));
            }
            else
            {
                var plan = TTestPower.Plan(options.Effect, options.Alpha, options.Power, !options.OneSample);
                var amount = options.OneSample ? $"{plan.PerGroup} values" : $"{plan.PerGroup} per group ({2 * plan.PerGroup} in all)";
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"a {kind} t-test needs {amount} to detect d = {options.Effect:0.###} at alpha {options.Alpha} with power {plan.Power * 100:0.#}%"));
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
