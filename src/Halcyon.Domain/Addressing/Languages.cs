namespace Halcyon.Domain.Addressing;

/// <summary>The languages a greeting can open in, each with its word for "hello" and its two-letter code (ISO 639-1).</summary>
internal static class Languages
{
    /// <summary>The languages and their word for "hello", in the order they are listed in messages.</summary>
    private static readonly (string Name, string Word)[] Table =
    [
        ("english", "Hello"),
        ("spanish", "Hola"),
        ("french", "Bonjour"),
        ("german", "Hallo"),
        ("italian", "Ciao"),
        ("portuguese", "Ol\u00e1"),
        ("chinese", "\u4f60\u597d"),
        ("vietnamese", "Xin ch\u00e0o"),
        ("korean", "\uc548\ub155\ud558\uc138\uc694"),
        ("lao", "\u0eaa\u0eb0\u0e9a\u0eb2\u0e8d\u0e94\u0eb5"),
        ("japanese", "\u3053\u3093\u306b\u3061\u306f"),
        ("russian", "\u041f\u0440\u0438\u0432\u0435\u0442"),
        ("hindi", "\u0928\u092e\u0938\u094d\u0924\u0947"),
        ("dutch", "Hallo"),
        ("swedish", "Hej"),
        ("polish", "Cze\u015b\u0107"),
        ("turkish", "Merhaba"),
        ("swahili", "Jambo"),
        ("greek", "\u0393\u03b5\u03b9\u03ac \u03c3\u03bf\u03c5"),
        ("arabic", "\u0645\u0631\u062d\u0628\u0627"),
        ("thai", "\u0e2a\u0e27\u0e31\u0e2a\u0e14\u0e35"),
        ("hebrew", "\u05e9\u05dc\u05d5\u05dd"),
        ("indonesian", "Halo")
    ];

    /// <summary>The two-letter locale codes (ISO 639-1) of the languages, mapped to the language name.</summary>
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "english", ["es"] = "spanish", ["fr"] = "french", ["de"] = "german", ["it"] = "italian", ["pt"] = "portuguese",
        ["zh"] = "chinese", ["vi"] = "vietnamese", ["ko"] = "korean", ["lo"] = "lao", ["ja"] = "japanese", ["ru"] = "russian",
        ["hi"] = "hindi", ["nl"] = "dutch", ["sv"] = "swedish", ["pl"] = "polish", ["tr"] = "turkish", ["sw"] = "swahili", ["el"] = "greek", ["ar"] = "arabic", ["th"] = "thai", ["he"] = "hebrew", ["id"] = "indonesian",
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
