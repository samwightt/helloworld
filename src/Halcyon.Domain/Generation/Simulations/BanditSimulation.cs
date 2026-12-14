namespace Halcyon.Domain.Generation.Simulations;

/// <summary>How one strategy fared on the bandit.</summary>
/// <param name="Strategy">The strategy's name.</param>
/// <param name="Reward">The wins collected.</param>
/// <param name="Regret">The expected wins lost by not always pulling the best arm.</param>
/// <param name="Pulls">How often each arm was pulled.</param>
internal sealed record BanditOutcome(string Strategy, int Reward, double Regret, IReadOnlyList<int> Pulls);

/// <summary>The multi-armed bandit: several slot machines with hidden win chances, and a fixed number of pulls to spend. Strategies that balance exploring unknown arms against exploiting the best so far (epsilon-greedy, UCB1, Thompson sampling) are compared with pulling at random.</summary>
internal static class BanditSimulation
{
    /// <summary>The strategy names, in the order they are reported.</summary>
    public static readonly IReadOnlyList<string> Strategies = ["random", "epsilon-greedy", "ucb1", "thompson"];

    /// <summary>The fewest arms.</summary>
    public const int LeastArms = 2;

    /// <summary>The most arms.</summary>
    public const int MostArms = 20;

    /// <summary>The most pulls per strategy.</summary>
    public const int MostRounds = 100_000;

    /// <summary>Plays every strategy against the same arms.</summary>
    /// <param name="chances">The win chance of each arm, each between 0 and 1.</param>
    /// <param name="rounds">The pulls each strategy gets, at least 1.</param>
    /// <param name="epsilon">How often epsilon-greedy explores at random, from 0 to 1.</param>
    /// <param name="seed">The seed; every strategy gets its own stream derived from it.</param>
    /// <returns>One outcome per entry of <see cref="Strategies" />.</returns>
    /// <exception cref="ArgumentException">There are too few or too many arms, or a chance is not between 0 and 1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The rounds or epsilon are out of range.</exception>
    public static IReadOnlyList<BanditOutcome> Play(IReadOnlyList<double> chances, int rounds, double epsilon, int seed)
    {
        ArgumentNullException.ThrowIfNull(chances);
        if (chances.Count is < LeastArms or > MostArms || chances.Any(chance => chance is < 0 or > 1 || double.IsNaN(chance)))
        {
            throw new ArgumentException($"Give {LeastArms} to {MostArms} arms, each with a win chance between 0 and 1.", nameof(chances));
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(rounds, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rounds, MostRounds);
        ArgumentOutOfRangeException.ThrowIfLessThan(epsilon, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(epsilon, 1);
        return [.. Strategies.Select((name, index) => Run(name, chances, rounds, epsilon, new Random(unchecked((seed * 31) + index))))];
    }

    private static BanditOutcome Run(string strategy, IReadOnlyList<double> chances, int rounds, double epsilon, Random random)
    {
        var arms = chances.Count;
        var pulls = new int[arms];
        var wins = new int[arms];
        var reward = 0;
        for (var round = 1; round <= rounds; round++)
        {
            var arm = strategy switch
            {
                "random" => random.Next(arms),
                "epsilon-greedy" => random.NextDouble() < epsilon ? random.Next(arms) : Best(arms, a => pulls[a] == 0 ? double.MaxValue : (double)wins[a] / pulls[a]),
                "ucb1" => Best(arms, a => pulls[a] == 0 ? double.MaxValue : ((double)wins[a] / pulls[a]) + Math.Sqrt(2 * Math.Log(round) / pulls[a])),
                _ => Best(arms, a => Beta(1 + wins[a], 1 + pulls[a] - wins[a], random)),
            };
            pulls[arm]++;
            if (random.NextDouble() < chances[arm])
            {
                wins[arm]++;
                reward++;
            }
        }

        var regret = (rounds * chances.Max()) - pulls.Select((count, a) => count * chances[a]).Sum();
        return new BanditOutcome(strategy, reward, regret, pulls);
    }

    private static int Best(int arms, Func<int, double> score)
    {
        var best = 0;
        var bestScore = score(0);
        for (var a = 1; a < arms; a++)
        {
            var value = score(a);
            if (value > bestScore)
            {
                best = a;
                bestScore = value;
            }
        }

        return best;
    }

    private static double Beta(int alpha, int beta, Random random)
    {
        var x = Gamma(alpha, random);
        return x / (x + Gamma(beta, random));
    }

    private static double Gamma(double shape, Random random)
    {
        var d = shape - (1.0 / 3);
        var c = 1 / Math.Sqrt(9 * d);
        while (true)
        {
            double x, v;
            do
            {
                x = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                v = 1 + (c * x);
            }
            while (v <= 0);
            v = v * v * v;
            var u = random.NextDouble();
            if (Math.Log(1 - u) < (0.5 * x * x) + d - (d * v) + (d * Math.Log(v)))
            {
                return d * v;
            }
        }
    }
}
