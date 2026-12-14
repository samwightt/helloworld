namespace Halcyon.Domain.Addressing;

/// <summary>The days of the week a greeting can be opened for ("Happy Friday"), from Monday to Sunday.</summary>
internal static class Weekdays
{
    /// <summary>The day names, Monday first, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = ["monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday"];

    /// <summary>What is said on each day, Monday first, in the languages that have their own day greetings.</summary>
    private static readonly Dictionary<string, string[]> Local = new()
    {
        ["spanish"] = ["Feliz lunes", "Feliz martes", "Feliz mi\u00e9rcoles", "Feliz jueves", "Feliz viernes", "Feliz s\u00e1bado", "Feliz domingo"],
        ["french"] = ["Bon lundi", "Bon mardi", "Bon mercredi", "Bon jeudi", "Bon vendredi", "Bon samedi", "Bon dimanche"],
        ["german"] = ["Sch\u00f6nen Montag", "Sch\u00f6nen Dienstag", "Sch\u00f6nen Mittwoch", "Sch\u00f6nen Donnerstag", "Sch\u00f6nen Freitag", "Sch\u00f6nen Samstag", "Sch\u00f6nen Sonntag"],
        ["italian"] = ["Buon luned\u00ec", "Buon marted\u00ec", "Buon mercoled\u00ec", "Buon gioved\u00ec", "Buon venerd\u00ec", "Buon sabato", "Buona domenica"],
        ["portuguese"] = ["Boa segunda-feira", "Boa ter\u00e7a-feira", "Boa quarta-feira", "Boa quinta-feira", "Boa sexta-feira", "Bom s\u00e1bado", "Bom domingo"],
        ["dutch"] = ["Fijne maandag", "Fijne dinsdag", "Fijne woensdag", "Fijne donderdag", "Fijne vrijdag", "Fijne zaterdag", "Fijne zondag"],
        ["swedish"] = ["Trevlig m\u00e5ndag", "Trevlig tisdag", "Trevlig onsdag", "Trevlig torsdag", "Trevlig fredag", "Trevlig l\u00f6rdag", "Trevlig s\u00f6ndag"],
        ["danish"] = ["Dejlig mandag", "Dejlig tirsdag", "Dejlig onsdag", "Dejlig torsdag", "Dejlig fredag", "Dejlig l\u00f8rdag", "Dejlig s\u00f8ndag"],
        ["catalan"] = ["Bon dilluns", "Bon dimarts", "Bon dimecres", "Bon dijous", "Bon divendres", "Bon dissabte", "Bon diumenge"],
        ["slovak"] = ["Pekn\u00fd pondelok", "Pekn\u00fd utorok", "Pekn\u00e1 streda", "Pekn\u00fd \u0161tvrtok", "Pekn\u00fd piatok", "Pekn\u00e1 sobota", "Pekn\u00e1 nede\u013ea"],
        ["icelandic"] = ["G\u00f3\u00f0an m\u00e1nudag", "G\u00f3\u00f0an \u00feri\u00f0judag", "G\u00f3\u00f0an mi\u00f0vikudag", "G\u00f3\u00f0an fimmtudag", "G\u00f3\u00f0an f\u00f6studag", "G\u00f3\u00f0an laugardag", "G\u00f3\u00f0an sunnudag"],
        ["bulgarian"] = ["\u0425\u0443\u0431\u0430\u0432 \u043f\u043e\u043d\u0435\u0434\u0435\u043b\u043d\u0438\u043a", "\u0425\u0443\u0431\u0430\u0432 \u0432\u0442\u043e\u0440\u043d\u0438\u043a", "\u0425\u0443\u0431\u0430\u0432\u0430 \u0441\u0440\u044f\u0434\u0430", "\u0425\u0443\u0431\u0430\u0432 \u0447\u0435\u0442\u0432\u044a\u0440\u0442\u044a\u043a", "\u0425\u0443\u0431\u0430\u0432 \u043f\u0435\u0442\u044a\u043a", "\u0425\u0443\u0431\u0430\u0432\u0430 \u0441\u044a\u0431\u043e\u0442\u0430", "\u0425\u0443\u0431\u0430\u0432\u0430 \u043d\u0435\u0434\u0435\u043b\u044f"],
        ["croatian"] = ["Sretan ponedjeljak", "Sretan utorak", "Sretna srijeda", "Sretan \u010detvrtak", "Sretan petak", "Sretna subota", "Sretna nedjelja"],
        ["czech"] = ["Hezk\u00e9 pond\u011bl\u00ed", "Hezk\u00e9 \u00fater\u00fd", "Hezkou st\u0159edu", "Hezk\u00fd \u010dtvrtek", "Hezk\u00fd p\u00e1tek", "Hezkou sobotu", "Hezkou ned\u011bli"],
        ["norwegian"] = ["God mandag", "God tirsdag", "God onsdag", "God torsdag", "God fredag", "God l\u00f8rdag", "God s\u00f8ndag"],
        ["slovenian"] = ["Lep ponedeljek", "Lep torek", "Lepa sreda", "Lep \u010detrtek", "Lep petek", "Lepa sobota", "Lepa nedelja"],
        ["russian"] = ["\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u043f\u043e\u043d\u0435\u0434\u0435\u043b\u044c\u043d\u0438\u043a\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0432\u0442\u043e\u0440\u043d\u0438\u043a\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u0441\u0440\u0435\u0434\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0447\u0435\u0442\u0432\u0435\u0440\u0433\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u043f\u044f\u0442\u043d\u0438\u0446\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u0441\u0443\u0431\u0431\u043e\u0442\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0432\u043e\u0441\u043a\u0440\u0435\u0441\u0435\u043d\u044c\u044f"],
        ["serbian"] = ["Sre\u0107an ponedeljak", "Sre\u0107an utorak", "Sre\u0107na sreda", "Sre\u0107an \u010detvrtak", "Sre\u0107an petak", "Sre\u0107na subota", "Sre\u0107na nedelja"],
        ["hungarian"] = ["Kellemes h\u00e9tf\u0151t", "Kellemes keddet", "Kellemes szerd\u00e1t", "Kellemes cs\u00fct\u00f6rt\u00f6k\u00f6t", "Kellemes p\u00e9ntek\u0065t", "Kellemes szombatot", "Kellemes vas\u00e1rnapot"],
    };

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
                words = language is not null && Languages.TryFindName(language, out var known) && Local.TryGetValue(known, out var local)
                    ? local[index]
                    : "Happy " + char.ToUpperInvariant(day[0]) + day[1..];
                return true;
            }
        }

        words = string.Empty;
        return false;
    }
}
