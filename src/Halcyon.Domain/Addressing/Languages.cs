namespace Halcyon.Domain.Addressing;

/// <summary>The languages a greeting can open in, each with its word for "hello" and its two-letter code (ISO 639-1).</summary>
internal static class Languages
{
    /// <summary>The languages with their word for "hello" and their word for "and", in the order they are listed in messages.</summary>
    private static readonly (string Name, string Word, string Conjunction)[] Table =
    [
        ("english", "Hello", "and"),
        ("spanish", "Hola", "y"),
        ("french", "Bonjour", "et"),
        ("german", "Hallo", "und"),
        ("italian", "Ciao", "e"),
        ("portuguese", "Ol\u00e1", "e"),
        ("chinese", "\u4f60\u597d", "\u548c"),
        ("vietnamese", "Xin ch\u00e0o", "v\u00e0"),
        ("korean", "\uc548\ub155\ud558\uc138\uc694", "\uc640"),
        ("lao", "\u0eaa\u0eb0\u0e9a\u0eb2\u0e8d\u0e94\u0eb5", "\u0ec1\u0ea5\u0eb0"),
        ("japanese", "\u3053\u3093\u306b\u3061\u306f", "\u3068"),
        ("russian", "\u041f\u0440\u0438\u0432\u0435\u0442", "\u0438"),
        ("hindi", "\u0928\u092e\u0938\u094d\u0924\u0947", "\u0914\u0930"),
        ("dutch", "Hallo", "en"),
        ("swedish", "Hej", "och"),
        ("polish", "Cze\u015b\u0107", "i"),
        ("turkish", "Merhaba", "ve"),
        ("swahili", "Jambo", "na"),
        ("greek", "\u0393\u03b5\u03b9\u03ac \u03c3\u03bf\u03c5", "\u03ba\u03b1\u03b9"),
        ("arabic", "\u0645\u0631\u062d\u0628\u0627", "\u0648"),
        ("thai", "\u0e2a\u0e27\u0e31\u0e2a\u0e14\u0e35", "\u0e41\u0e25\u0e30"),
        ("hebrew", "\u05e9\u05dc\u05d5\u05dd", "\u05d5"),
        ("indonesian", "Halo", "dan"),
        ("czech", "Ahoj", "a"),
        ("finnish", "Hei", "ja"),
        ("norwegian", "Hei", "og"),
        ("hungarian", "Szia", "\u00e9s"),
        ("danish", "Hej", "og"),
        ("romanian", "Salut", "\u0219i"),
        ("icelandic", "Hall\u00f3", "og"),
        ("catalan", "Hola", "i"),
        ("slovak", "Ahoj", "a"),
        ("lithuanian", "Labas", "ir"),
        ("estonian", "Tere", "ja"),
        ("latvian", "Sveiki", "un"),
        ("croatian", "Bok", "i"),
        ("slovenian", "\u017divjo", "in"),
        ("serbian", "Zdravo", "i"),
        ("afrikaans", "Hallo", "en"),
        ("tagalog", "Kumusta", "at"),
        ("welsh", "Helo", "a"),
        ("maltese", "Bon\u0121u", "u"),
        ("basque", "Kaixo", "eta"),
        ("galician", "Ola", "e"),
        ("esperanto", "Saluton", "kaj"),
        ("armenian", "\u0532\u0561\u0580\u0565\u0582", "\u0587"),
        ("mongolian", "\u0421\u0430\u0439\u043d\u0020\u0443\u0443", "\u0431\u0430"),
        ("uzbek", "Salom", "va"),
        ("nepali", "\u0928\u092e\u0938\u094d\u0924\u0947", "\u0930"),
        ("kazakh", "\u0421\u04d9\u043b\u0435\u043c", "\u0436\u04d9\u043d\u0435"),
        ("bengali", "\u09a8\u09ae\u09b8\u09cd\u0995\u09be\u09b0", "\u098f\u09ac\u0982"),
        ("tamil", "\u0bb5\u0ba3\u0b95\u0bcd\u0b95\u0bae\u0bcd", "\u0bae\u0bb1\u0bcd\u0bb1\u0bc1\u0bae\u0bcd"),
        ("urdu", "\u0627\u0644\u0633\u0644\u0627\u0645\u0020\u0639\u0644\u06cc\u06a9\u0645", "\u0627\u0648\u0631"),
        ("malay", "Salam", "dan"),
        ("amharic", "\u1230\u120b\u121d", "\u12a5\u1293"),
        ("burmese", "\u1019\u1004\u103a\u1039\u1002\u101c\u102c\u1015\u102b", "\u1014\u103e\u1004\u1037\u103a"),
        ("khmer", "\u179f\u17bd\u179f\u17d2\u178f\u17b8", "\u1793\u17b7\u1784"),
        ("sinhala", "\u0d86\u0dba\u0dd4\u0db6\u0ddd\u0dc0\u0db1\u0dca", "\u0dc3\u0dc4"),
        ("malayalam", "\u0d28\u0d2e\u0d38\u0d4d\u0d15\u0d3e\u0d30\u0d02", "\u0d12\u0d2a\u0d4d\u0d2a\u0d02"),
        ("punjabi", "\u0a38\u0a24 \u0a38\u0a4d\u0a30\u0a40 \u0a05\u0a15\u0a3e\u0a32", "\u0a05\u0a24\u0a47"),
        ("gujarati", "\u0aa8\u0aae\u0ab8\u0acd\u0aa4\u0ac7", "\u0a85\u0aa8\u0ac7"),
        ("kannada", "\u0ca8\u0cae\u0cb8\u0ccd\u0c95\u0cbe\u0cb0", "\u0cae\u0ca4\u0ccd\u0ca4\u0cc1"),
        ("marathi", "\u0928\u092e\u0938\u094d\u0915\u093e\u0930", "\u0906\u0923\u093f"),
        ("telugu", "\u0c28\u0c2e\u0c38\u0c4d\u0c15\u0c3e\u0c30\u0c02", "\u0c2e\u0c30\u0c3f\u0c2f\u0c41"),
        ("georgian", "\u10d2\u10d0\u10db\u10d0\u10e0\u10ef\u10dd\u10d1\u10d0", "\u10d3\u10d0"),
        ("albanian", "P\u00ebrsh\u00ebndetje", "dhe"),
        ("persian", "\u0633\u0644\u0627\u0645", "\u0648"),
        ("bulgarian", "\u0417\u0434\u0440\u0430\u0432\u0435\u0439", "\u0438")
    ];

    /// <summary>The two-letter locale codes (ISO 639-1) of the languages, mapped to the language name.</summary>
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "english", ["es"] = "spanish", ["fr"] = "french", ["de"] = "german", ["it"] = "italian", ["pt"] = "portuguese",
        ["zh"] = "chinese", ["vi"] = "vietnamese", ["ko"] = "korean", ["lo"] = "lao", ["ja"] = "japanese", ["ru"] = "russian",
        ["hi"] = "hindi", ["nl"] = "dutch", ["sv"] = "swedish", ["pl"] = "polish", ["tr"] = "turkish", ["sw"] = "swahili", ["el"] = "greek", ["ar"] = "arabic", ["th"] = "thai", ["he"] = "hebrew", ["id"] = "indonesian", ["cs"] = "czech", ["fi"] = "finnish", ["no"] = "norwegian", ["hu"] = "hungarian", ["da"] = "danish", ["ro"] = "romanian", ["is"] = "icelandic", ["ca"] = "catalan", ["sk"] = "slovak", ["bg"] = "bulgarian", ["lt"] = "lithuanian", ["et"] = "estonian", ["lv"] = "latvian", ["hr"] = "croatian", ["sl"] = "slovenian", ["sr"] = "serbian", ["af"] = "afrikaans", ["tl"] = "tagalog", ["cy"] = "welsh", ["mt"] = "maltese", ["eu"] = "basque", ["gl"] = "galician", ["eo"] = "esperanto", ["ka"] = "georgian", ["am"] = "amharic", ["te"] = "telugu", ["mr"] = "marathi", ["kn"] = "kannada", ["gu"] = "gujarati", ["pa"] = "punjabi", ["ml"] = "malayalam", ["si"] = "sinhala", ["km"] = "khmer", ["my"] = "burmese", ["ms"] = "malay", ["ur"] = "urdu", ["ta"] = "tamil", ["bn"] = "bengali", ["kk"] = "kazakh", ["ne"] = "nepali", ["uz"] = "uzbek", ["mn"] = "mongolian", ["hy"] = "armenian", ["sq"] = "albanian", ["fa"] = "persian",
    };

    /// <summary>The language names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = Table.Select(language => language.Name).ToArray();

    /// <summary>The language codes, one line each in the language order, written <c>fr = french</c>.</summary>
    public static IReadOnlyList<string> CodeLines { get; } = Table
        .Select(language => $"{Codes.First(code => code.Value == language.Name).Key} = {language.Name}")
        .ToArray();

    /// <summary>Finds a language's word for "hello" by its name or its two-letter code.</summary>
    /// <param name="nameOrCode">The language name (<c>french</c>) or code (<c>fr</c>), in any case.</param>
    /// <param name="word">The opening word, when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="nameOrCode"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nameOrCode"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string nameOrCode, out string word)
    {
        Argument.NotNull(nameOrCode, typeof(Languages));
        var name = Codes.TryGetValue(nameOrCode.Trim(), out var named) ? named : nameOrCode;
        foreach (var language in Table)
        {
            if (string.Equals(language.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                word = language.Word;
                return true;
            }
        }

        word = string.Empty;
        return false;
    }

    /// <summary>Finds a language's name from its name or its two-letter code.</summary>
    /// <param name="nameOrCode">The language name (<c>french</c>) or code (<c>fr</c>), in any case.</param>
    /// <param name="name">The language's name in lower case, when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="nameOrCode"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nameOrCode"/> is <see langword="null"/>.</exception>
    public static bool TryFindName(string nameOrCode, out string name)
    {
        Argument.NotNull(nameOrCode, typeof(Languages));
        var typed = Codes.TryGetValue(nameOrCode.Trim(), out var named) ? named : nameOrCode.Trim();
        name = Names.FirstOrDefault(known => string.Equals(known, typed, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
        return name.Length > 0;
    }

    /// <summary>Finds a language's word for "and", the one that joins the last two names of a list.</summary>
    /// <param name="nameOrCode">The language name (<c>french</c>) or code (<c>fr</c>), in any case.</param>
    /// <param name="conjunction">The word for "and", when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="nameOrCode"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nameOrCode"/> is <see langword="null"/>.</exception>
    public static bool TryFindConjunction(string nameOrCode, out string conjunction)
    {
        Argument.NotNull(nameOrCode, typeof(Languages));
        var name = Codes.TryGetValue(nameOrCode.Trim(), out var named) ? named : nameOrCode;
        foreach (var language in Table)
        {
            if (string.Equals(language.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                conjunction = language.Conjunction;
                return true;
            }
        }

        conjunction = string.Empty;
        return false;
    }

    /// <summary>Finds the language a locale such as <c>fr_FR.UTF-8</c> or <c>pt-BR</c> speaks.</summary>
    /// <param name="locale">The locale, as an environment variable such as <c>LANG</c> holds it.</param>
    /// <param name="name">The language's name, when the locale's language is known.</param>
    /// <returns><see langword="true"/> when the part of <paramref name="locale"/> before any <c>_</c>, <c>-</c>, <c>.</c> or <c>@</c> is a known two-letter code.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="locale"/> is <see langword="null"/>.</exception>
    public static bool TryFindByLocale(string locale, out string name)
    {
        Argument.NotNull(locale, typeof(Languages));
        var code = locale.Split('_', '-', '.', '@')[0].Trim();
        return Codes.TryGetValue(code, out name!);
    }
}
