namespace Halcyon.Domain.Text.Similarity;

/// <summary>Ranks candidate lines by how close they are to a query.</summary>
internal static class FuzzyMatcher
{
    /// <summary>Ranks candidates.</summary>
    /// <param name="candidates">The lines to rank; blank lines are ignored.</param>
    /// <param name="query">The text to be close to.</param>
    /// <param name="maxDistance">The largest edit distance to keep, at least 0.</param>
    /// <param name="ignoreCase"><see langword="true" /> to compare letters regardless of case.</param>
    /// <returns>The kept candidates with their distance, nearest first; equally near ones keep their original order.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDistance" /> is negative.</exception>
    public static IReadOnlyList<(string Line, int Distance)> Rank(IEnumerable<string> candidates, string query, int maxDistance, bool ignoreCase)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfNegative(maxDistance);
        var wanted = ignoreCase ? query.ToLowerInvariant() : query;
        return candidates
            .Where(line => line.Trim().Length > 0)
            .Select((line, index) => (line, index, distance: EditDistance.Between(ignoreCase ? line.ToLowerInvariant() : line, wanted)))
            .Where(entry => entry.distance <= maxDistance)
            .OrderBy(entry => entry.distance)
            .ThenBy(entry => entry.index)
            .Select(entry => (entry.line, entry.distance))
            .ToArray();
    }
}
