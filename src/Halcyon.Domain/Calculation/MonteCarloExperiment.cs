namespace Halcyon.Domain.Calculation;

/// <summary>A random experiment whose repeated trials estimate a number that is also known exactly, so the estimate can be judged.</summary>
internal sealed class MonteCarloExperiment
{
    /// <summary>The most trials a run may use.</summary>
    public const int MostTrials = 10_000_000;

    private readonly Func<Random, double> _trial;
    private readonly Func<double, double> _estimate;

    private MonteCarloExperiment(string name, string question, double exact, Func<Random, double> trial, Func<double, double> estimate)
    {
        Name = name;
        Question = question;
        Exact = exact;
        _trial = trial;
        _estimate = estimate;
    }

    /// <summary>Gets the short name.</summary>
    public string Name { get; }

    /// <summary>Gets what is being estimated, in words.</summary>
    public string Question { get; }

    /// <summary>Gets the true value being estimated.</summary>
    public double Exact { get; }

    /// <summary>Gets the names of the experiments <see cref="Create" /> knows.</summary>
    public static IReadOnlyList<string> Names { get; } = ["pi", "buffon", "birthday", "monty", "coupon"];

    /// <summary>Creates an experiment by name.</summary>
    /// <param name="name">One of <see cref="Names" />, in any letter case.</param>
    /// <param name="size">The group size for <c>birthday</c> (default 23) or the coupon count for <c>coupon</c> (default 10); ignored by the others.</param>
    /// <returns>The experiment.</returns>
    /// <exception cref="ArgumentException">The name is unknown.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range for the experiment.</exception>
    public static MonteCarloExperiment Create(string name, int? size = null) => name?.ToLowerInvariant() switch
    {
        "pi" => Pi(),
        "buffon" => Buffon(),
        "birthday" => Birthday(size ?? 23),
        "monty" => Monty(),
        "coupon" => Coupon(size ?? 10),
        _ => throw new ArgumentException($"'{name}' is not an experiment; choose {string.Join(", ", Names)}.", nameof(name)),
    };

    /// <summary>Creates the dart-throwing estimate of π: a random point in a square lies inside the quarter circle with probability π/4.</summary>
    /// <returns>The experiment.</returns>
    public static MonteCarloExperiment Pi() =>
        new("pi", "pi, from darts thrown at a square with a quarter circle in it", Math.PI, random => Math.Pow(random.NextDouble(), 2) + Math.Pow(random.NextDouble(), 2) < 1 ? 4 : 0, mean => mean);

    /// <summary>Creates Buffon's needle: a needle as long as the line spacing is dropped on ruled paper and crosses a line with probability 2/π.</summary>
    /// <returns>The experiment.</returns>
    public static MonteCarloExperiment Buffon() =>
        new("buffon", "pi, from needles dropped on ruled paper (Buffon's needle)", Math.PI, random => random.NextDouble() * 0.5 <= 0.5 * Math.Sin(random.NextDouble() * Math.PI / 2) ? 1 : 0, mean => mean == 0 ? double.PositiveInfinity : 2 / mean);

    /// <summary>Creates the birthday problem: the chance that some two of a number of people share a birthday.</summary>
    /// <param name="people">2 to 365.</param>
    /// <returns>The experiment.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="people" /> is out of range.</exception>
    public static MonteCarloExperiment Birthday(int people)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(people, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(people, 365);
        var allDifferent = Enumerable.Range(0, people).Aggregate(1.0, (product, index) => product * (365 - index) / 365);
        return new MonteCarloExperiment(
            "birthday",
            $"the chance that two of {people} people share a birthday",
            1 - allDifferent,
            random => Enumerable.Range(0, people).Select(_ => random.Next(365)).Distinct().Count() < people ? 1 : 0,
            mean => mean);
    }

    /// <summary>Creates the Monty Hall problem: the chance of winning the car by switching doors.</summary>
    /// <returns>The experiment.</returns>
    public static MonteCarloExperiment Monty() =>
        new("monty", "the chance of winning the car in the Monty Hall game by switching", 2.0 / 3, MontyTrial, mean => mean);

    /// <summary>Creates the coupon collector's problem: the average number of random draws needed to see every one of several coupons.</summary>
    /// <param name="coupons">1 to 1000.</param>
    /// <returns>The experiment.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="coupons" /> is out of range.</exception>
    public static MonteCarloExperiment Coupon(int coupons)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(coupons, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(coupons, 1000);
        return new MonteCarloExperiment(
            "coupon",
            $"the average number of draws to collect all {coupons} coupons",
            coupons * Enumerable.Range(1, coupons).Sum(index => 1.0 / index),
            random =>
            {
                var seen = new HashSet<int>();
                var draws = 0;
                while (seen.Count < coupons)
                {
                    seen.Add(random.Next(coupons));
                    draws++;
                }

                return draws;
            },
            mean => mean);
    }

    /// <summary>Runs the experiment and reports the running estimate as it settles.</summary>
    /// <param name="trials">1 to <see cref="MostTrials" />.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The estimate after 1, 10, 100, … trials and after the last trial.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trials" /> is out of range.</exception>
    public IReadOnlyList<(int Trials, double Estimate)> Run(int trials, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(trials, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trials, MostTrials);
        var checkpoints = new List<(int, double)>();
        double total = 0;
        var next = 1;
        for (var done = 1; done <= trials; done++)
        {
            total += _trial(random);
            if (done == next || done == trials)
            {
                checkpoints.Add((done, _estimate(total / done)));
                next = done == next ? checked(next * 10) : next;
            }
        }

        return checkpoints;
    }

    private static double MontyTrial(Random random)
    {
        var car = random.Next(3);
        var pick = random.Next(3);
        var opened = Enumerable.Range(0, 3).First(door => door != pick && door != car);
        var switched = Enumerable.Range(0, 3).First(door => door != pick && door != opened);
        return switched == car ? 1 : 0;
    }
}
