namespace Halcyon.Domain.Addressing;

/// <summary>
/// A table of fixed-length phrase lists, one list per language (the four day-part greetings, the seven weekday
/// greetings). It owns the one lookup rule every localised greeting shares: the language may be given by name or
/// two-letter code, and a language without a list simply has no phrase (so the caller falls back to English).
/// Checking the list length when the table is built means a language with a missing or extra phrase fails at once,
/// not as an out-of-range error on some later lookup.
/// </summary>
internal sealed class LocalizedPhrases
{
    /// <summary>The phrases of each language, by the language's name.</summary>
    private readonly IReadOnlyDictionary<string, string[]> table;

    /// <summary>Creates the table.</summary>
    /// <param name="length">How many phrases every language's list has.</param>
    /// <param name="table">The phrases of each language, by the language's name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="table"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A language's list is not <paramref name="length"/> phrases long, or is for a language that is not known.</exception>
    public LocalizedPhrases(int length, IReadOnlyDictionary<string, string[]> table)
    {
        this.table = Argument.NotNull(table, typeof(LocalizedPhrases));
        foreach (var (language, phrases) in table)
        {
            if (phrases.Length != length)
            {
                throw new ArgumentException($"The {language} list has {phrases.Length} phrases but every list needs {length}.", nameof(table));
            }

            if (!Addressing.Languages.TryFindName(language, out _))
            {
                throw new ArgumentException($"{language} is not a known language.", nameof(table));
            }
        }
    }

    /// <summary>The languages that have phrases of their own, in no particular order.</summary>
    public IEnumerable<string> Covered => table.Keys;

    /// <summary>Finds one phrase in a language.</summary>
    /// <param name="language">A language name or two-letter code, or <see langword="null"/> for none.</param>
    /// <param name="index">Which phrase, counting from 0.</param>
    /// <param name="phrase">The phrase in the language, when it has its own.</param>
    /// <returns><see langword="true"/> when the language is known and has phrases of its own; <see langword="false"/> means the caller should use its English default.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the lists.</exception>
    public bool TryFind(string? language, int index, out string phrase)
    {
        phrase = string.Empty;
        if (language is null || !Addressing.Languages.TryFindName(language, out var known) || !table.TryGetValue(known, out var phrases))
        {
            return false;
        }

        phrase = phrases[index];
        return true;
    }
}
