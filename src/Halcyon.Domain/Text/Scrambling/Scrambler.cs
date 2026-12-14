using System.Text;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Scrambling;

/// <summary>
/// Mixes text up in a chosen way while leaving everything that is not a letter (spaces, punctuation, digits, line breaks) exactly where it was.
/// A "word" is a run of letters. The same seed always gives the same result.
/// </summary>
internal static class Scrambler
{
    private static readonly Regex Letters = new(@"\p{L}[\p{L}\p{M}]*", RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));

    /// <summary>
    /// Scrambles text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="mode">How to mix it.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The scrambled text, the same length as the original in every mode but <see cref="ScrambleMode.Words" />, where it has the same words.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> or <paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode" /> is not a defined mode.</exception>
    public static string Scramble(string text, ScrambleMode mode, Random random)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(random);
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Not a scramble mode.");
        }

        if (mode == ScrambleMode.Words)
        {
            var words = Letters.Matches(text).Select(match => match.Value).ToList();
            Shuffle(words, random);
            var next = 0;
            return Letters.Replace(text, _ => words[next++]);
        }

        return Letters.Replace(text, match => ScrambleWord(match.Value, mode, random));
    }

    private static string ScrambleWord(string word, ScrambleMode mode, Random random)
    {
        // A letter and its combining marks travel together, so accents stay on their letters.
        var units = new List<string>();
        var current = new StringBuilder();
        foreach (var c in word)
        {
            if (!char.IsLetter(c) && current.Length > 0)
            {
                current.Append(c);
                continue;
            }

            if (current.Length > 0)
            {
                units.Add(current.ToString());
                current.Clear();
            }

            current.Append(c);
        }

        units.Add(current.ToString());
        if (mode == ScrambleMode.Inner)
        {
            if (units.Count > 3)
            {
                var middle = units.GetRange(1, units.Count - 2);
                Shuffle(middle, random);
                return units[0] + string.Concat(middle) + units[^1];
            }

            return word;
        }

        Shuffle(units, random);
        return string.Concat(units);
    }

    private static void Shuffle<T>(List<T> items, Random random)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var other = random.Next(index + 1);
            (items[index], items[other]) = (items[other], items[index]);
        }
    }
}
