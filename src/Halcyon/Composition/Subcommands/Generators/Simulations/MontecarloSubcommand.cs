using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon montecarlo</c>: runs random experiments (darts, Buffon's needle, birthdays, Monty Hall, coupons) and watches the estimate settle.</summary>
internal sealed class MontecarloSubcommand : OperandsSubcommand<(int Trials, int Seed, int? Size), MonteCarloExperiment>
{
    private static readonly string[] Names = ["pi", "buffon", "birthday", "monty", "coupon"];

    private const string Trials = "--trials";
    private const string Seed = "--seed";
    private const string Size = "--size";

    /// <inheritdoc />
    public override string Name => "montecarlo";

    /// <inheritdoc />
    public override string Summary => "Estimate pi, the birthday paradox, Monty Hall and more by random experiment, and watch the estimate settle.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon montecarlo <{string.Join('|', Names)}>... [{Trials} <n>] [{Seed} <n>] [{Size} <n>]   (default 100000 trials; {Size} is the people for birthday, 23, or the coupons, 10)";

    /// <inheritdoc />
    protected override string MissingOperands => $"Name at least one experiment: {string.Join(", ", Names)}.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Trials, Seed, Size];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Trials, int Seed, int? Size) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Trials, 1, MonteCarloExperiment.MostTrials, 100_000, out var trials, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        int? size = null;
        if (parsed.TryGet(Size, out _))
        {
            if (!parsed.TryGetBoundedNumber(Size, 1, 1000, 0, out var given, out problem))
            {
                return false;
            }

            size = given;
        }

        options = (trials, seed, size);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (int Trials, int Seed, int? Size) options, out MonteCarloExperiment operand, out string? problem)
    {
        operand = null!;
        problem = null;
        try
        {
            operand = text.ToLowerInvariant() switch
            {
                "pi" => MonteCarloExperiment.Pi(),
                "buffon" => MonteCarloExperiment.Buffon(),
                "birthday" => MonteCarloExperiment.Birthday(options.Size ?? 23),
                "monty" => MonteCarloExperiment.Monty(),
                "coupon" => MonteCarloExperiment.Coupon(options.Size ?? 10),
                _ => throw new ArgumentException($"'{text}' is not an experiment; choose {string.Join(", ", Names)}."),
            };
        }
        catch (ArgumentException exception)
        {
            problem = exception.Message.Split(" (Parameter")[0];
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Trials, int Seed, int? Size) options, IReadOnlyList<MonteCarloExperiment> operands, SubcommandIo io)
    {
        var random = new Random(options.Seed);
        foreach (var experiment in operands)
        {
            io.Out.WriteLine($"{experiment.Name}: {experiment.Question}");
            var checkpoints = experiment.Run(options.Trials, random);
            var width = checkpoints[^1].Trials.ToString(CultureInfo.InvariantCulture).Length;
            foreach (var (trials, estimate) in checkpoints)
            {
                io.Out.WriteLine($"  {trials.ToString(CultureInfo.InvariantCulture).PadLeft(width)} trials: {Format(estimate)}");
            }

            var final = checkpoints[^1].Estimate;
            io.Out.WriteLine($"  exact: {Format(experiment.Exact)} (off by {(100 * Math.Abs(final - experiment.Exact) / experiment.Exact).ToString("0.##", CultureInfo.InvariantCulture)}%)");
        }

        return ExitCode.Success;
    }

    private static string Format(double value) => double.IsInfinity(value) ? "∞" : value.ToString("0.#####", CultureInfo.InvariantCulture);
}
