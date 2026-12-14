namespace Halcyon.Domain.Text.Wordle;

/// <summary>Scores a guess against an answer the way Wordle does: <c>g</c> for a letter in the right place, <c>y</c> for a letter elsewhere in the word, <c>b</c> for a letter not (or no longer) available.</summary>
internal static class WordleFeedback
{
    /// <summary>Scores a guess.</summary>
    /// <param name="guess">The guess; case is ignored.</param>
    /// <param name="answer">The answer, of the same length; case is ignored.</param>
    /// <returns>One character per letter. A letter is <c>y</c> only while the answer still has an unmatched copy of it, so repeated letters are scored correctly (guessing "speed" against "abide" marks only one e).</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The words differ in length.</exception>
    public static string Score(string guess, string answer)
    {
        ArgumentNullException.ThrowIfNull(guess);
        ArgumentNullException.ThrowIfNull(answer);
        if (guess.Length != answer.Length)
        {
            throw new ArgumentException($"'{guess}' and '{answer}' differ in length.");
        }

        var g = guess.ToLowerInvariant();
        var a = answer.ToLowerInvariant();
        var result = new char[g.Length];
        var remaining = new Dictionary<char, int>();
        for (var index = 0; index < g.Length; index++)
        {
            if (g[index] == a[index])
            {
                result[index] = 'g';
            }
            else
            {
                remaining[a[index]] = remaining.GetValueOrDefault(a[index]) + 1;
            }
        }

        for (var index = 0; index < g.Length; index++)
        {
            if (result[index] == 'g')
            {
                continue;
            }

            if (remaining.GetValueOrDefault(g[index]) > 0)
            {
                result[index] = 'y';
                remaining[g[index]]--;
            }
            else
            {
                result[index] = 'b';
            }
        }

        return new string(result);
    }
}
