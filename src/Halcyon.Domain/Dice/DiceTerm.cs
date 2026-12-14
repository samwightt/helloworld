using System.Globalization;

namespace Halcyon.Domain.Dice;

/// <summary>One term of a <see cref="DiceExpression" />: a group of dice (rolling many and keeping the best or worst few) or a plain number, added or subtracted.</summary>
/// <param name="Sign">1 when the term is added, -1 when it is subtracted.</param>
/// <param name="Dice">How many dice are rolled; 0 for a plain number.</param>
/// <param name="Sides">How many sides each die has.</param>
/// <param name="Keep">How many of the dice count towards the total.</param>
/// <param name="KeepLowest">Whether the lowest dice are kept instead of the highest.</param>
/// <param name="Constant">The number, when <paramref name="Dice" /> is 0.</param>
internal sealed record DiceTerm(int Sign, int Dice, int Sides, int Keep, bool KeepLowest, int Constant)
{
    private const double EnumerationLimit = 2_000_000;
    private const int SampleSize = 200_000;

    /// <summary>Works out how likely each value of this term is, before its sign is applied.</summary>
    /// <returns>Each possible value with its probability, and whether the probabilities are exact (otherwise estimated from a fixed sample).</returns>
    public (SortedDictionary<int, double> Chances, bool Exact) Outcomes()
    {
        if (Dice == 0)
        {
            return (new SortedDictionary<int, double> { [Constant] = 1 }, true);
        }

        if (Keep == Dice)
        {
            var sums = new SortedDictionary<int, double> { [0] = 1 };
            for (var die = 0; die < Dice; die++)
            {
                var next = new SortedDictionary<int, double>();
                foreach (var (sum, chance) in sums)
                {
                    for (var face = 1; face <= Sides; face++)
                    {
                        next[sum + face] = next.GetValueOrDefault(sum + face) + chance / Sides;
                    }
                }

                sums = next;
            }

            return (sums, true);
        }

        return Math.Pow(Sides, Dice) <= EnumerationLimit ? (Enumerate(), true) : (Sample(), false);
    }

    private SortedDictionary<int, double> Enumerate()
    {
        var counts = new Dictionary<int, long>();
        var faces = new int[Dice];
        var outcomes = (long)Math.Pow(Sides, Dice);
        for (long outcome = 0; outcome < outcomes; outcome++)
        {
            var rest = outcome;
            for (var die = 0; die < Dice; die++)
            {
                faces[die] = (int)(rest % Sides) + 1;
                rest /= Sides;
            }

            var kept = KeptSum(faces);
            counts[kept] = counts.GetValueOrDefault(kept) + 1;
        }

        return new SortedDictionary<int, double>(counts.ToDictionary(pair => pair.Key, pair => (double)pair.Value / outcomes));
    }

    private SortedDictionary<int, double> Sample()
    {
        var random = new Random(1);
        var counts = new Dictionary<int, int>();
        var faces = new int[Dice];
        for (var sample = 0; sample < SampleSize; sample++)
        {
            for (var die = 0; die < Dice; die++)
            {
                faces[die] = random.Next(1, Sides + 1);
            }

            var kept = KeptSum(faces);
            counts[kept] = counts.GetValueOrDefault(kept) + 1;
        }

        return new SortedDictionary<int, double>(counts.ToDictionary(pair => pair.Key, pair => (double)pair.Value / SampleSize));
    }

    private int KeptSum(int[] faces) => (KeepLowest ? faces.Order() : faces.OrderDescending()).Take(Keep).Sum();

    /// <summary>Rolls this term.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The value (kept dice summed, or the number) and how it is shown, dice that were not kept marked with <c>~</c>.</returns>
    public (int Value, string Shown) Roll(Random random)
    {
        if (Dice == 0)
        {
            return (Constant, Constant.ToString(CultureInfo.InvariantCulture));
        }

        var rolls = Enumerable.Range(0, Dice).Select(_ => random.Next(1, Sides + 1)).ToList();
        var order = rolls.Select((value, index) => (value, index)).OrderBy(pair => KeepLowest ? pair.value : -pair.value).ThenBy(pair => pair.index).ToList();
        var kept = order.Take(Keep).Select(pair => pair.index).ToHashSet();
        var shown = string.Join(", ", rolls.Select((value, index) => (kept.Contains(index) ? "" : "~") + value.ToString(CultureInfo.InvariantCulture)));
        return (rolls.Where((_, index) => kept.Contains(index)).Sum(), $"[{shown}]");
    }
}
