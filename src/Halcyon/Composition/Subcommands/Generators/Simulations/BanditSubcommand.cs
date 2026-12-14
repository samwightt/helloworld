using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon bandit</c>: pits explore-or-exploit strategies against slot machines with hidden win chances and compares their regret.</summary>
internal sealed class BanditSubcommand : OptionsSubcommand<(IReadOnlyList<double> Chances, int Rounds, double Epsilon, int Seed)>
{
    private const string Arm = "--arm";
    private const string Rounds = "--rounds";
    private const string Epsilon = "--epsilon";
    private const string Seed = "--seed";

    private static readonly double[] DefaultChances = [0.2, 0.5, 0.7];

    /// <inheritdoc />
    public override string Name => "bandit";

    /// <inheritdoc />
    public override string Summary => "Race explore-or-exploit strategies (epsilon-greedy, UCB1, Thompson) on slot machines with hidden odds.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bandit [{Arm} <win chance>]... [{Rounds} <n>] [{Epsilon} <0-1>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rounds, Epsilon, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Arm];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (IReadOnlyList<double> Chances, int Rounds, double Epsilon, int Seed) options, out string? problem)
    {
        options = default;
        var chances = new List<double>();
        foreach (var text in parsed.GetAll(Arm))
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var chance) || chance is < 0 or > 1)
            {
                problem = $"{Arm} must be a win chance between 0 and 1, not '{text}'.";
                return false;
            }

            chances.Add(chance);
        }

        if (!parsed.TryGetBoundedNumber(Rounds, 1, BanditSimulation.MostRounds, 1000, out var rounds, out problem)
            || !parsed.TryGetBoundedDouble(Epsilon, 0, 1, 0.1, out var epsilon, out problem)
            || !parsed.TryGetSeed(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (chances.Count == 0 ? DefaultChances : chances, rounds, epsilon, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((IReadOnlyList<double> Chances, int Rounds, double Epsilon, int Seed) options, SubcommandIo io)
    {
        try
        {
            var outcomes = BanditSimulation.Play(options.Chances, options.Rounds, options.Epsilon, options.Seed);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Chances.Count} arms (win chances {string.Join(", ", options.Chances.Select(c => c.ToString("0.##", CultureInfo.InvariantCulture)))}), {options.Rounds} pulls each"));
            var width = outcomes.Max(outcome => outcome.Strategy.Length);
            foreach (var outcome in outcomes)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{outcome.Strategy.PadRight(width)}  won {outcome.Reward,6}  regret {outcome.Regret,8:0.#}  pulls {string.Join("/", outcome.Pulls)}"));
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
