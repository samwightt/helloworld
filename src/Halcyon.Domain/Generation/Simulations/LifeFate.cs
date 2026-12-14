namespace Halcyon.Domain.Generation.Simulations;

/// <summary>How a Game of Life pattern ends up.</summary>
internal enum LifeOutcome
{
    /// <summary>Every cell dies.</summary>
    Extinct,

    /// <summary>The pattern stops changing.</summary>
    StillLife,

    /// <summary>The pattern repeats the same sequence of grids forever (including gliders wrapping round the grid).</summary>
    Cycle,

    /// <summary>The pattern was still changing when the search gave up.</summary>
    Undecided,
}

/// <summary>The fate of a pattern.</summary>
/// <param name="Outcome">How it ends up.</param>
/// <param name="Generation">The generation where the end state is first reached: when everything is dead, or when the repeating sequence begins; the number of generations tried when undecided.</param>
/// <param name="Period">How many generations the repeat takes (1 for a still life); 0 when extinct or undecided.</param>
/// <param name="Population">How many cells are alive in the generation reached.</param>
internal sealed record LifeFate(LifeOutcome Outcome, int Generation, int Period, int Population)
{
    /// <summary>Puts the fate into words.</summary>
    /// <returns>A one-line report such as <c>repeats every 2 generations from generation 0 (3 cells)</c>.</returns>
    public string Describe() => Outcome switch
    {
        LifeOutcome.Extinct => $"extinct: everything is dead by generation {Generation}",
        LifeOutcome.StillLife => $"still life from generation {Generation} ({Population} cells)",
        LifeOutcome.Cycle => $"repeats every {Period} generations from generation {Generation} ({Population} cells)",
        _ => $"undecided after {Generation} generations ({Population} cells alive)",
    };
}

/// <summary>Runs a Game of Life pattern until it dies out or repeats, and says which.</summary>
internal static class LifeFateFinder
{
    /// <summary>Follows a pattern.</summary>
    /// <param name="start">The first generation.</param>
    /// <param name="limit">The most generations to try.</param>
    /// <returns>The pattern's fate.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit" /> is negative.</exception>
    public static LifeFate Find(Life start, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        var seen = new Dictionary<string, int>();
        var life = start;
        for (var generation = 0; generation <= limit; generation++)
        {
            if (life.Population == 0)
            {
                return new LifeFate(LifeOutcome.Extinct, generation, 0, 0);
            }

            var key = life.Render();
            if (seen.TryGetValue(key, out var first))
            {
                var period = generation - first;
                return new LifeFate(period == 1 ? LifeOutcome.StillLife : LifeOutcome.Cycle, first, period, life.Population);
            }

            seen[key] = generation;
            life = life.Next();
        }

        return new LifeFate(LifeOutcome.Undecided, limit, 0, life.Population);
    }
}
