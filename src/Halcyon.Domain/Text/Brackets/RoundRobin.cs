namespace Halcyon.Domain.Text.Brackets;

/// <summary>A round-robin schedule: every entrant plays every other exactly once (or twice, home and away).</summary>
internal static class RoundRobin
{
    /// <summary>One round of fixtures.</summary>
    /// <param name="Matches">The pairings, home side first.</param>
    /// <param name="Rest">The entrant who sits the round out (when there is an odd number), or <see langword="null" />.</param>
    internal sealed record Round(IReadOnlyList<(string Home, string Away)> Matches, string? Rest);

    /// <summary>Makes the schedule with the circle method: one entrant stays fixed while the rest rotate, so every round everybody plays at most once.</summary>
    /// <param name="entrants">The entrants, 2 to <see cref="TournamentBracket.MaximumEntrants" />, all different.</param>
    /// <param name="doubleRound"><see langword="true" /> for a second leg with home and away swapped, after the first.</param>
    /// <returns>n-1 rounds for an even number n of entrants and n rounds for an odd number (each entrant resting once); twice as many with <paramref name="doubleRound" />.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="entrants" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">There are too few or too many entrants, or two are the same.</exception>
    public static IReadOnlyList<Round> Schedule(IReadOnlyList<string> entrants, bool doubleRound)
    {
        ArgumentNullException.ThrowIfNull(entrants);
        if (entrants.Count is < TournamentBracket.MinimumEntrants or > TournamentBracket.MaximumEntrants)
        {
            throw new ArgumentException($"A schedule needs {TournamentBracket.MinimumEntrants} to {TournamentBracket.MaximumEntrants} entrants, not {entrants.Count}.", nameof(entrants));
        }

        if (entrants.Distinct().Count() != entrants.Count)
        {
            throw new ArgumentException("Every entrant must be different.", nameof(entrants));
        }

        var ring = entrants.Select(name => (string?)name).ToList();
        if (ring.Count % 2 == 1)
        {
            ring.Add(null);
        }

        var rounds = new List<Round>();
        for (var round = 0; round < ring.Count - 1; round++)
        {
            var matches = new List<(string, string)>();
            string? rest = null;
            for (var index = 0; index < ring.Count / 2; index++)
            {
                var (first, second) = (ring[index], ring[ring.Count - 1 - index]);
                if (first is null || second is null)
                {
                    rest = first ?? second;
                }
                else
                {
                    matches.Add(index == 0 && round % 2 == 1 ? (second, first) : (first, second));
                }
            }

            rounds.Add(new Round(matches, rest));
            ring.Insert(1, ring[^1]);
            ring.RemoveAt(ring.Count - 1);
        }

        return doubleRound ? [.. rounds, .. rounds.Select(round => new Round(round.Matches.Select(match => (match.Away, match.Home)).ToArray(), round.Rest))] : rounds;
    }
}
