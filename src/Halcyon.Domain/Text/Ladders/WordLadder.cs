namespace Halcyon.Domain.Text.Ladders;

/// <summary>Finds word ladders: chains of words that change one letter at a time (cold, cord, card, ward, warm).</summary>
internal static class WordLadder
{
    /// <summary>Finds the shortest ladder between two words.</summary>
    /// <param name="words">The words that may be used as steps, one per entry; case is ignored, and words of other lengths never take part.</param>
    /// <param name="from">The first word; it need not be in <paramref name="words" />.</param>
    /// <param name="to">The last word; it need not be in <paramref name="words" />.</param>
    /// <returns>The words from <paramref name="from" /> to <paramref name="to" />, in lower case, or <see langword="null" /> when no ladder exists. When several shortest ladders exist, the one found first by a breadth-first search in word-list order is returned.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The two words are blank or of different lengths.</exception>
    public static IReadOnlyList<string>? Find(IEnumerable<string> words, string from, string to)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var start = from.Trim().ToLowerInvariant();
        var goal = to.Trim().ToLowerInvariant();
        if (start.Length == 0 || start.Length != goal.Length)
        {
            throw new ArgumentException("The two words must be non-blank and have the same length.");
        }

        var vocabulary = words.Select(word => word.Trim().ToLowerInvariant()).Where(word => word.Length == start.Length).Append(start).Append(goal).Distinct().ToList();
        var buckets = new Dictionary<string, List<string>>();
        foreach (var word in vocabulary)
        {
            foreach (var key in Keys(word))
            {
                if (!buckets.TryGetValue(key, out var bucket))
                {
                    buckets[key] = bucket = [];
                }

                bucket.Add(word);
            }
        }

        var parents = new Dictionary<string, string?> { [start] = null };
        var queue = new Queue<string>([start]);
        while (queue.Count > 0 && !parents.ContainsKey(goal))
        {
            var word = queue.Dequeue();
            foreach (var next in Keys(word).SelectMany(key => buckets[key]).Where(next => !parents.ContainsKey(next)))
            {
                parents[next] = word;
                queue.Enqueue(next);
            }
        }

        if (!parents.ContainsKey(goal))
        {
            return null;
        }

        var ladder = new List<string>();
        for (string? step = goal; step is not null; step = parents[step])
        {
            ladder.Add(step);
        }

        ladder.Reverse();
        return ladder;
    }

    private static IEnumerable<string> Keys(string word) =>
        Enumerable.Range(0, word.Length).Select(index => word[..index] + '*' + word[(index + 1)..]);
}
