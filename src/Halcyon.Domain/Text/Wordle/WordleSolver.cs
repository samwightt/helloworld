namespace Halcyon.Domain.Text.Wordle;

/// <summary>Narrows a word list down using Wordle clues, and suggests the next guess.</summary>
internal static class WordleSolver
{
    /// <summary>Finds the words that agree with every clue.</summary>
    /// <param name="words">The word list; case is ignored and duplicates are dropped.</param>
    /// <param name="clues">Each guess made and the feedback it got (see <see cref="WordleFeedback" />).</param>
    /// <returns>The words that would have produced exactly that feedback for every guess, in list order.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    public static IReadOnlyList<string> Candidates(IEnumerable<string> words, IEnumerable<(string Guess, string Pattern)> clues)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(clues);
        var rules = clues.ToArray();
        return words
            .Select(word => word.ToLowerInvariant())
            .Distinct()
            .Where(word => rules.All(clue => word.Length == clue.Guess.Length && WordleFeedback.Score(clue.Guess, word) == clue.Pattern.ToLowerInvariant()))
            .ToArray();
    }

    /// <summary>Picks the guess that tells the most.</summary>
    /// <param name="candidates">The words still possible.</param>
    /// <returns>The candidate whose feedback would split the candidates into the most distinct groups (the earliest on a tie), or <see langword="null" /> when there are none. Only candidates are considered, so a suggestion can win outright.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="candidates" /> is <see langword="null" />.</exception>
    public static string? Suggest(IReadOnlyList<string> candidates)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        return candidates.Count == 0
            ? null
            : candidates.Select((guess, index) => (guess, index, groups: candidates.Select(answer => WordleFeedback.Score(guess, answer)).Distinct().Count()))
                .OrderByDescending(entry => entry.groups).ThenBy(entry => entry.index).First().guess;
    }
}
