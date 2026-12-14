using Halcyon.Composition.Cli;
namespace Halcyon.Composition.Cli.Choices;

/// <summary>The languages a user may pick with <c>--language</c>, each supplying its word for "hello".</summary>
internal static class GreetingLanguages
{
    /// <summary>The languages and their word for "hello", in the order they are listed in messages.</summary>
    private static readonly NamedTable<string> Table = new(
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
        ("indonesian", "Halo"));

    /// <summary>The two-letter locale codes (ISO 639-1) of the languages, by language name.</summary>
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "english", ["es"] = "spanish", ["fr"] = "french", ["de"] = "german", ["it"] = "italian", ["pt"] = "portuguese",
        ["zh"] = "chinese", ["vi"] = "vietnamese", ["ko"] = "korean", ["lo"] = "lao", ["ja"] = "japanese", ["ru"] = "russian",
        ["hi"] = "hindi", ["nl"] = "dutch", ["sv"] = "swedish", ["pl"] = "polish", ["tr"] = "turkish", ["sw"] = "swahili", ["el"] = "greek", ["ar"] = "arabic", ["th"] = "thai", ["he"] = "hebrew", ["id"] = "indonesian",
    };

    /// <summary>The language names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a language's word for "hello".</summary>
    /// <param name="name">The language name, in any case.</param>
    /// <param name="word">The opening word, when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string word) => Table.TryFind(name, out word);

    /// <summary>Finds the language a locale such as <c>fr_FR.UTF-8</c> or <c>pt-BR</c> speaks.</summary>
    /// <param name="locale">The locale, as an environment variable such as <c>LANG</c> holds it.</param>
    /// <param name="name">The language's name, when the locale's language is known.</param>
    /// <returns><see langword="true"/> when the part of <paramref name="locale"/> before any <c>_</c>, <c>-</c>, <c>.</c> or <c>@</c> is a known two-letter code.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="locale"/> is <see langword="null"/>.</exception>
    public static bool TryFindByLocale(string locale, out string name)
    {
        ArgumentNullException.ThrowIfNull(locale);

        var code = locale.Split('_', '-', '.', '@')[0].Trim();
        name = "";
        return Codes.TryGetValue(code, out name!);
    }
}
