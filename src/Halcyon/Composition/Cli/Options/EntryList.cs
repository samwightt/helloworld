using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>
/// The shared skeleton of every option whose value is a comma-separated list read entry by entry
/// (<c>--language-cycle</c>, <c>--case-cycle</c>, <c>--echo-cycle</c> and the like): split the text, refuse an
/// empty entry, and turn each entry into a value with a reader that says what is wrong with an entry it
/// cannot use. Each option supplies only its entry reader, so the list handling and its wording live once.
/// </summary>
internal static class EntryList
{
    /// <summary>Turns one entry of a list into a value.</summary>
    /// <typeparam name="T">What an entry becomes.</typeparam>
    /// <param name="entry">The entry, trimmed.</param>
    /// <param name="value">The value, when the entry can be used.</param>
    /// <param name="problem">A sentence saying what is wrong with the entry, when it cannot.</param>
    /// <returns><see langword="true"/> when the entry can be used.</returns>
    public delegate bool EntryReader<T>(string entry, out T value, out string? problem);

    /// <summary>Reads a whole list.</summary>
    /// <typeparam name="T">What each entry becomes.</typeparam>
    /// <param name="text">What the user typed, such as <c>french,german</c>.</param>
    /// <param name="option">The option the list belongs to, named in the problem when an entry is empty.</param>
    /// <param name="noun">What an entry is called in that problem (<c>language</c>), as in "has an empty language in its list".</param>
    /// <param name="read">Turns an entry into a value.</param>
    /// <param name="items">The values, in the order typed; empty on failure.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every entry can be used.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead<T>(string text, string option, string noun, EntryReader<T> read, out IReadOnlyList<T> items, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(noun);
        ArgumentNullException.ThrowIfNull(read);

        items = [];
        problem = null;
        if (!NameList.TrySplit(text, out var entries))
        {
            problem = $"{option} has an empty {noun} in its list.";
            return false;
        }

        var values = new List<T>();
        foreach (var entry in entries)
        {
            if (!read(entry, out var value, out problem))
            {
                return false;
            }

            values.Add(value);
        }

        items = values;
        return true;
    }
}
