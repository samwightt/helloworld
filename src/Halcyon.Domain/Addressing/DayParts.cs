using System.Globalization;

namespace Halcyon.Domain.Addressing;

/// <summary>The parts of the day a greeting can be opened for, the words said in each and the hour rule that decides which part an hour falls in.</summary>
internal static class DayParts
{
    /// <summary>The parts of the day and what is said in each, in the order they are listed in messages.</summary>
    private static readonly (string Name, string Words)[] Parts =
    [
        ("morning", "Good morning"),
        ("afternoon", "Good afternoon"),
        ("evening", "Good evening"),
        ("night", "Good night"),
    ];

    /// <summary>What is said in each part of the day, in the order of <see cref="Names"/>, in the languages that have their own day-part greetings.</summary>
    private static readonly Dictionary<string, string[]> Local = new()
    {
        ["spanish"] = ["Buenos d\u00edas", "Buenas tardes", "Buenas tardes", "Buenas noches"],
        ["french"] = ["Bonjour", "Bonjour", "Bonsoir", "Bonne nuit"],
        ["german"] = ["Guten Morgen", "Guten Tag", "Guten Abend", "Gute Nacht"],
        ["italian"] = ["Buongiorno", "Buon pomeriggio", "Buonasera", "Buonanotte"],
        ["portuguese"] = ["Bom dia", "Boa tarde", "Boa noite", "Boa noite"],
    };

    /// <summary>The part names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = Parts.Select(part => part.Name).ToArray();

    /// <summary>Finds the words for a part of the day.</summary>
    /// <param name="name">The part's name, in any case.</param>
    /// <param name="words">The opening words, when the part is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a part of the day.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string words)
    {
        Argument.NotNull(name, typeof(DayParts));
        foreach (var part in Parts)
        {
            if (string.Equals(part.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                words = part.Words;
                return true;
            }
        }

        words = string.Empty;
        return false;
    }

    /// <summary>Finds the words for a part of the day in a language, falling back to English when the language has none of its own.</summary>
    /// <param name="name">The part's name, in any case.</param>
    /// <param name="language">A language name or two-letter code, or <see langword="null"/> for English.</param>
    /// <param name="words">The opening words, when the part is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a part of the day.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, string? language, out string words)
    {
        if (!TryFind(name, out words))
        {
            return false;
        }

        if (language is not null && Languages.TryFindName(language, out var known) && Local.TryGetValue(known, out var local))
        {
            words = local[Array.FindIndex(Parts, part => string.Equals(part.Name, name, StringComparison.OrdinalIgnoreCase))];
        }

        return true;
    }

    /// <summary>Names the part of the day an hour belongs to: morning 5 to 11, afternoon 12 to 16, evening 17 to 20, otherwise night.</summary>
    /// <param name="hour">The hour of the day, 0 to 23.</param>
    /// <returns>The part's name, one of <see cref="Names"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="hour"/> is not from 0 to 23.</exception>
    public static string At(int hour) => hour switch
    {
        < 0 or > 23 => throw new ArgumentOutOfRangeException(nameof(hour), hour, "An hour of the day is from 0 to 23."),
        >= 5 and < 12 => "morning",
        >= 12 and < 17 => "afternoon",
        >= 17 and < 21 => "evening",
        _ => "night",
    };

    /// <summary>Reads an hour of the day written either on the 24-hour clock (<c>14</c>) or the 12-hour clock (<c>2pm</c>, <c>12am</c>, <c>2 PM</c>).</summary>
    /// <param name="text">The hour as the user wrote it.</param>
    /// <param name="hour">The hour on the 24-hour clock, 0 to 23, when the text is valid.</param>
    /// <returns><see langword="true"/> when <paramref name="text"/> is a 0 to 23 hour, or a 1 to 12 hour followed by <c>am</c> or <c>pm</c> (12am is midnight, 12pm is noon).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryParseHour(string text, out int hour)
    {
        var trimmed = Argument.NotNull(text, typeof(DayParts)).Trim();
        hour = 0;
        var pm = trimmed.EndsWith("pm", StringComparison.OrdinalIgnoreCase);
        var twelveHour = pm || trimmed.EndsWith("am", StringComparison.OrdinalIgnoreCase);
        var digits = twelveHour ? trimmed[..^2].TrimEnd() : trimmed;
        if (!int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
        {
            return false;
        }

        if (twelveHour)
        {
            if (value is < 1 or > 12)
            {
                return false;
            }

            hour = value % 12 + (pm ? 12 : 0);
            return true;
        }

        hour = value;
        return value <= 23;
    }
}
