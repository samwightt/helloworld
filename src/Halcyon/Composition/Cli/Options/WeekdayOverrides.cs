using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--on-for</c>: <c>name=day</c> pairs opening for particular people with the words of a day of the week, named (<c>friday</c>) or given as a date (<c>2026-12-25</c>).</summary>
internal static class WeekdayOverrides
{
    /// <summary>Reads the pairs and turns each day into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=friday,Grace=2026-12-25</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="own">Each person with their salutation, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=day</c> and every day is a day name or a valid date.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem) =>
        TryRead(text, recase, null, out own, out problem);

    /// <summary>Reads the pairs, writing each day in a language's own words when it has them.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=friday,Grace=2026-12-25</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="language">The <c>--language</c> typed (name or code), or <see langword="null"/> for English.</param>
    /// <param name="own">Each person with their salutation, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=day</c> and every day is a day name or a valid date.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> or <paramref name="recase"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, string? language, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        own = [];
        if (!PairList.TryRead(text, CommandLine.OnForOption, "name=day", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, Salutation>>();
        foreach (var (name, day) in pairs)
        {
            if (!Weekdays.TryFind(day, language, out var words))
            {
                problem = $"Unknown day '{day}' for {name}. Choose one of: {string.Join(", ", Weekdays.Names)}, or a date such as 2026-12-25.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, new Salutation(recase(words))));
        }

        own = read;
        return true;
    }
}
