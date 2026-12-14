namespace Halcyon.Domain.Text.Similarity;

/// <summary>The phonetic algorithms that give similar-sounding English words the same code.</summary>
internal enum PhoneticAlgorithm
{
    /// <summary>American Soundex: a letter and three digits, such as R163.</summary>
    Soundex,

    /// <summary>Refined Soundex: a letter and a longer digit string that keeps vowel positions, such as B1905.</summary>
    Refined,
}

/// <summary>Computes phonetic codes of words.</summary>
internal static class PhoneticCode
{
    /// <summary>Encodes a word.</summary>
    /// <param name="word">A word; anything that is not an ASCII letter is ignored, and case does not matter.</param>
    /// <param name="algorithm">The algorithm.</param>
    /// <returns>The code, in capital letters.</returns>
    /// <exception cref="ArgumentException">The word has no letters.</exception>
    public static string Encode(string word, PhoneticAlgorithm algorithm)
    {
        ArgumentNullException.ThrowIfNull(word);
        var letters = new string([.. word.Where(char.IsAsciiLetter).Select(char.ToUpperInvariant)]);
        if (letters.Length == 0)
        {
            throw new ArgumentException($"'{word}' has no letters to encode.", nameof(word));
        }

        return algorithm == PhoneticAlgorithm.Soundex ? Soundex(letters) : Refined(letters);
    }

    /// <summary>Groups words that share a code.</summary>
    /// <param name="words">The words; those with no letters are skipped.</param>
    /// <param name="algorithm">The algorithm.</param>
    /// <returns>Each code with its distinct words (case-insensitively, in first-seen order), ordered by code.</returns>
    public static IReadOnlyList<(string Code, IReadOnlyList<string> Words)> Group(IEnumerable<string> words, PhoneticAlgorithm algorithm)
    {
        ArgumentNullException.ThrowIfNull(words);
        return [.. words.Where(word => word.Any(char.IsAsciiLetter))
            .GroupBy(word => Encode(word, algorithm), StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => (group.Key, (IReadOnlyList<string>)[.. group.Distinct(StringComparer.OrdinalIgnoreCase)]))];
    }

    private static string Soundex(string letters)
    {
        const string groups = "BFPV|CGJKQSXZ|DT|L|MN|R";
        char Digit(char letter)
        {
            var index = Array.FindIndex(groups.Split('|'), group => group.Contains(letter, StringComparison.Ordinal));
            return index < 0 ? '0' : (char)('1' + index);
        }

        var code = new System.Text.StringBuilder().Append(letters[0]);
        var previous = Digit(letters[0]);
        foreach (var letter in letters.Skip(1))
        {
            var digit = Digit(letter);
            if (digit != '0' && digit != previous)
            {
                code.Append(digit);
            }

            if (letter is not ('H' or 'W'))
            {
                previous = digit;
            }
        }

        return code.ToString().PadRight(4, '0')[..4];
    }

    private static string Refined(string letters)
    {
        const string groups = "BP|FV|CKS|GJ|QXZ|DT|L|MN|R";
        char Digit(char letter)
        {
            var index = Array.FindIndex(groups.Split('|'), group => group.Contains(letter, StringComparison.Ordinal));
            return index < 0 ? '0' : (char)('1' + index);
        }

        var code = new System.Text.StringBuilder().Append(letters[0]);
        var previous = ' ';
        foreach (var letter in letters)
        {
            var digit = Digit(letter);
            if (digit != previous)
            {
                code.Append(digit);
            }

            previous = digit;
        }

        return code.ToString();
    }
}
