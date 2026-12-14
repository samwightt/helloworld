namespace Halcyon.Domain.Addressing;

/// <summary>The days of the week a greeting can be opened for ("Happy Friday"), from Monday to Sunday.</summary>
internal static class Weekdays
{
    /// <summary>The day names, Monday first, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = ["monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday"];

    /// <summary>Finds the words that open a greeting on a day of the week.</summary>
    /// <param name="name">The day's name, in any case.</param>
    /// <param name="words">The opening words, such as <c>Happy Friday</c>, when the day is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a day of the week.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string words)
    {
        Argument.NotNull(name, typeof(Weekdays));
        foreach (var day in Names)
        {
            if (string.Equals(day, name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                words = "Happy " + char.ToUpperInvariant(day[0]) + day[1..];
                return true;
            }
        }

        words = string.Empty;
        return false;
    }
}
