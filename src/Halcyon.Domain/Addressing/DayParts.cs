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
        ["dutch"] = ["Goedemorgen", "Goedemiddag", "Goedenavond", "Goedenacht"],
        ["swedish"] = ["God morgon", "God eftermiddag", "God kv\u00e4ll", "God natt"],
        ["norwegian"] = ["God morgen", "God ettermiddag", "God kveld", "God natt"],
        ["finnish"] = ["Hyv\u00e4\u00e4 huomenta", "Hyv\u00e4\u00e4 p\u00e4iv\u00e4\u00e4", "Hyv\u00e4\u00e4 iltaa", "Hyv\u00e4\u00e4 y\u00f6t\u00e4"],
        ["czech"] = ["Dobr\u00e9 r\u00e1no", "Dobr\u00e9 odpoledne", "Dobr\u00fd ve\u010der", "Dobrou noc"],
        ["russian"] = ["\u0414\u043e\u0431\u0440\u043e\u0435 \u0443\u0442\u0440\u043e", "\u0414\u043e\u0431\u0440\u044b\u0439 \u0434\u0435\u043d\u044c", "\u0414\u043e\u0431\u0440\u044b\u0439 \u0432\u0435\u0447\u0435\u0440", "\u0421\u043f\u043e\u043a\u043e\u0439\u043d\u043e\u0439 \u043d\u043e\u0447\u0438"],
        ["indonesian"] = ["Selamat pagi", "Selamat siang", "Selamat sore", "Selamat malam"],
        ["hungarian"] = ["J\u00f3 reggelt", "J\u00f3 napot", "J\u00f3 est\u00e9t", "J\u00f3 \u00e9jszak\u00e1t"],
        ["danish"] = ["God morgen", "God eftermiddag", "God aften", "Godnat"],
        ["romanian"] = ["Bun\u0103 diminea\u021ba", "Bun\u0103 ziua", "Bun\u0103 seara", "Noapte bun\u0103"],
        ["icelandic"] = ["G\u00f3\u00f0an daginn", "G\u00f3\u00f0an daginn", "Gott kv\u00f6ld", "G\u00f3\u00f0a n\u00f3tt"],
        ["catalan"] = ["Bon dia", "Bona tarda", "Bon vespre", "Bona nit"],
        ["slovak"] = ["Dobr\u00e9 r\u00e1no", "Dobr\u00fd de\u0148", "Dobr\u00fd ve\u010der", "Dobr\u00fa noc"],
        ["bulgarian"] = ["\u0414\u043e\u0431\u0440\u043e \u0443\u0442\u0440\u043e", "\u0414\u043e\u0431\u044a\u0440 \u0434\u0435\u043d", "\u0414\u043e\u0431\u044a\u0440 \u0432\u0435\u0447\u0435\u0440", "\u041b\u0435\u043a\u0430 \u043d\u043e\u0449"],
        ["lithuanian"] = ["Labas rytas", "Laba diena", "Labas vakaras", "Labanakt"],
        ["estonian"] = ["Tere hommikust", "Tere p\u00e4evast", "Tere \u00f5htust", "Head \u00f6\u00f6d"],
        ["latvian"] = ["Labr\u012bt", "Labdien", "Labvakar", "Ar labu nakti"],
        ["croatian"] = ["Dobro jutro", "Dobar dan", "Dobra ve\u010der", "Laku no\u0107"],
        ["slovenian"] = ["Dobro jutro", "Dober dan", "Dober ve\u010der", "Lahko no\u010d"],
        ["serbian"] = ["Dobro jutro", "Dobar dan", "Dobro ve\u010de", "Laku no\u0107"],
        ["turkish"] = ["G\u00fcnayd\u0131n", "T\u00fcnayd\u0131n", "\u0130yi ak\u015famlar", "\u0130yi geceler"],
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
