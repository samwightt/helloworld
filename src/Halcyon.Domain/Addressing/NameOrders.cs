using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Addressing;

/// <summary>The ways several names can be put in order; each is a function from the names as given to the names as greeted.</summary>
internal static class NameOrders
{
    /// <summary>Keeps the given order.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names as they are.</returns>
    public static IReadOnlyList<string> Given(IReadOnlyList<string> names) => Argument.NotNull(names, typeof(NameOrders));

    /// <summary>Sorts by name, ignoring case.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names in ascending order; equal names keep their given order.</returns>
    public static IReadOnlyList<string> Ascending(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>Sorts by name backwards, ignoring case.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names in descending order; equal names keep their given order.</returns>
    public static IReadOnlyList<string> Descending(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(name => name, StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>Flips the given order without sorting.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names last to first.</returns>
    public static IReadOnlyList<string> Reversed(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).Reverse().ToArray();

    /// <summary>Sorts the shortest name first, counting visible characters, and puts names of equal length in alphabetical order.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by length, then alphabetically ignoring case; names equal in both keep their given order.</returns>
    public static IReadOnlyList<string> ByLengthThenAlphabet(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderBy(TextExtent.Measure).ThenBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>Puts the names with the most vowels (a, e, i, o, u, in either case) first.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by vowel count, most first; names with equally many keep their given order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> MostVowelsFirst(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(Vowels.Count).ToArray();

    /// <summary>Puts the names with the most consonants (letters other than a, e, i, o, u) first.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by consonant count, most first; names with equally many keep their given order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> MostConsonantsFirst(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(Vowels.CountConsonants).ToArray();

    /// <summary>Puts the names that read the same backwards (like <c>Ada</c>) before the rest.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The palindromic names first, then the others; each group keeps its given order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> PalindromesFirst(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(Palindromes.Is).ToArray();

    /// <summary>Sorts the names by their last letter, as if they were read back to front, ignoring case.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names ordered by their last letter (<c>Ada</c> and <c>Eva</c> before <c>Bo</c>); names ending in the same letter keep their given order, and names with no letters come first.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> ByLastLetter(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderBy(LastLetter).ToArray();

    /// <summary>Finds the last letter of a name, in lower case.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The last letter, or the null character when the name has none.</returns>
    private static char LastLetter(string name) =>
        name.LastOrDefault(char.IsLetter) is var letter && letter != '\0' ? char.ToLowerInvariant(letter) : '\0';

    /// <summary>Puts the names with the most different letters first, ignoring case.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by how many different letters they use (<c>Grace</c> has 5, <c>Anna</c> has 2), most first; names with equally many keep their given order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> MostDistinctLettersFirst(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(name => name.Where(char.IsLetter).Select(char.ToLowerInvariant).Distinct().Count()).ToArray();

    /// <summary>Starts with the middle name and works outwards, the opposite of <see cref="OutsideIn"/>.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names in the reverse of the outside-in order, so the two ends are greeted last: <c>A B C D E</c> becomes <c>C D B E A</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> MiddleOut(IReadOnlyList<string> names) =>
        OutsideIn(names).Reverse().ToArray();

    /// <summary>Alternates the shortest name with the longest, then the next shortest with the next longest, and so on.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names ordered by length and then taken alternately from the short and the long end, so <c>Al Bobby Cy Dorothy</c> becomes <c>Al Dorothy Cy Bobby</c>; names of equal length keep their given order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> ShortAndLongAlternating(IReadOnlyList<string> names) =>
        OutsideIn(Shortest(names));

    /// <summary>Moves the first name to the end, so the second is greeted first.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names turned one place to the left: <c>A B C D</c> becomes <c>B C D A</c>; fewer than two names are unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Rotated(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).Skip(1).Concat(names.Take(1)).ToArray();

    /// <summary>Weaves the first half of the given order with the second, like riffling two halves of a deck.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The first name, the first of the second half, the second name, the second of the second half, and so on; with an odd count the first half is the longer one and ends the list.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Interleaved(IReadOnlyList<string> names)
    {
        Argument.NotNull(names, typeof(NameOrders));
        var middle = (names.Count + 1) / 2;
        var result = new List<string>(names.Count);
        for (var index = 0; index < middle; index++)
        {
            result.Add(names[index]);
            if (middle + index < names.Count)
            {
                result.Add(names[middle + index]);
            }
        }

        return result;
    }

    /// <summary>Takes names alternately from the front and the back of the given order, so the two ends are greeted first.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The first name, the last, the second, the second to last, and so on until the middle.</returns>
    public static IReadOnlyList<string> OutsideIn(IReadOnlyList<string> names)
    {
        Argument.NotNull(names, typeof(NameOrders));
        var result = new List<string>(names.Count);
        for (int low = 0, high = names.Count - 1; low <= high; low++, high--)
        {
            result.Add(names[low]);
            if (low != high)
            {
                result.Add(names[high]);
            }
        }

        return result;
    }

    /// <summary>Sorts the shortest name first, counting visible characters.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by length; names of equal length keep their given order.</returns>
    public static IReadOnlyList<string> Shortest(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderBy(TextExtent.Measure).ToArray();

    /// <summary>Sorts the longest name first, counting visible characters.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by length, longest first; names of equal length keep their given order.</returns>
    public static IReadOnlyList<string> Longest(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderByDescending(TextExtent.Measure).ToArray();

    /// <summary>Sorts by each name's last word, ignoring case.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The names by surname; people sharing one keep their given order.</returns>
    public static IReadOnlyList<string> BySurname(IReadOnlyList<string> names) =>
        Argument.NotNull(names, typeof(NameOrders)).OrderBy(NameParts.Surname, StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>Mixes the names up, the same way every time for the same seed.</summary>
    /// <param name="names">The names.</param>
    /// <param name="seed">What fixes the mix; the same seed and names always give the same order.</param>
    /// <returns>The names shuffled by a Fisher-Yates shuffle driven by a random generator started from <paramref name="seed"/>.</returns>
    public static IReadOnlyList<string> Shuffled(IReadOnlyList<string> names, int seed)
    {
        var random = new Random(seed);
        var shuffled = Argument.NotNull(names, typeof(NameOrders)).ToArray();
        for (var i = shuffled.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        return shuffled;
    }

    /// <summary>Puts the people picked out by a list of names or patterns first, in the list's order.</summary>
    /// <param name="names">The names.</param>
    /// <param name="priority">The names or <see cref="NamePattern"/>s, most wanted first.</param>
    /// <returns>The names matching the first entry (in their given order), then those matching the second and so on, then everyone else in their given order; each name appears once, under the first entry that picks it out.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Prioritised(IReadOnlyList<string> names, IReadOnlyList<string> priority)
    {
        Argument.NotNull(names, typeof(NameOrders));
        var patterns = Argument.NotNull(priority, typeof(NameOrders)).Select(entry => new NamePattern(entry)).ToArray();
        var rank = (string name) => Array.FindIndex(patterns, pattern => pattern.IsMatch(name)) is var found and >= 0 ? found : patterns.Length;
        return names.OrderBy(rank).ToArray();
    }
}
