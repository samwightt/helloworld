namespace Halcyon.Domain.Text.Symmetry;

/// <summary>A palindrome found in a text.</summary>
/// <param name="Letters">How many letters and digits it has.</param>
/// <param name="Text">The passage as written, punctuation and spacing included.</param>
/// <param name="Index">Where the passage starts in the original text.</param>
internal sealed record Palindrome(int Letters, string Text, int Index);

/// <summary>Finds the longest palindromes in a text, ignoring case, spacing and punctuation ("A man, a plan, a canal: Panama").</summary>
internal static class PalindromeFinder
{
    /// <summary>Finds the longest palindromic passages.</summary>
    /// <param name="text">The text to search.</param>
    /// <param name="minimumLetters">The fewest letters and digits a passage needs to be reported.</param>
    /// <param name="top">The most passages to report.</param>
    /// <returns>Passages that cannot be extended in either direction, longest first and then earliest, without two passages spelling the same letters.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimumLetters" /> or <paramref name="top" /> is less than 1.</exception>
    public static IReadOnlyList<Palindrome> Find(string text, int minimumLetters, int top)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minimumLetters, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(top, 1);
        var positions = Enumerable.Range(0, text.Length).Where(index => char.IsLetterOrDigit(text[index])).ToArray();
        var letters = positions.Select(index => char.ToLowerInvariant(text[index])).ToArray();
        var found = new List<Palindrome>();
        for (var centre = 0; centre < 2 * letters.Length - 1; centre++)
        {
            var (left, right) = (centre / 2, centre / 2 + centre % 2);
            while (left >= 0 && right < letters.Length && letters[left] == letters[right])
            {
                (left, right) = (left - 1, right + 1);
            }

            (left, right) = (left + 1, right - 1);
            if (right - left + 1 >= minimumLetters)
            {
                found.Add(new Palindrome(right - left + 1, text[positions[left]..(positions[right] + 1)], positions[left]));
            }
        }

        return found
            .OrderByDescending(palindrome => palindrome.Letters).ThenBy(palindrome => palindrome.Index)
            .DistinctBy(palindrome => new string(palindrome.Text.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray()))
            .Take(top).ToList();
    }
}
