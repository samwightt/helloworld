namespace Halcyon.Domain.Addressing;

/// <summary>The days of the week a greeting can be opened for ("Happy Friday"), from Monday to Sunday.</summary>
internal static class Weekdays
{
    /// <summary>The day names, Monday first, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = ["monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday"];

    /// <summary>Finds the words that open a greeting on a day of the week.</summary>
    /// <param name="name">The day's name, in any case, or a calendar date written <c>yyyy-MM-dd</c> (which stands for its day of the week).</param>
    /// <param name="words">The opening words, such as <c>Happy Friday</c>, when the day is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a day of the week or is a valid date.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string words) => TryFind(name, null, out words);

    /// <summary>Finds the words that open a greeting on a day of the week, in a language's own words when it has them.</summary>
    /// <param name="name">The day's name, in any case, or a calendar date written <c>yyyy-MM-dd</c>.</param>
    /// <param name="language">A language name or two-letter code, or <see langword="null"/> for English ("Happy Friday"); languages without day greetings also give English.</param>
    /// <param name="words">The opening words, such as <c>Bon vendredi</c>, when the day is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a day of the week or is a valid date.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, string? language, out string words)
    {
        Argument.NotNull(name, typeof(Weekdays));
        var wanted = name.Trim();
        if (DateOnly.TryParseExact(wanted, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var date))
        {
            wanted = date.DayOfWeek.ToString();
        }

        for (var index = 0; index < Names.Count; index++)
        {
            var day = Names[index];
            if (string.Equals(day, wanted, StringComparison.OrdinalIgnoreCase))
            {
                words = WeekdayPhrases.Table.TryFind(language, index, out var local)
                    ? local
                    : "Happy " + char.ToUpperInvariant(day[0]) + day[1..];
                return true;
            }
        }

        words = string.Empty;
        return false;
    }
}
