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
        ("swahili", "Jambo"));

    /// <summary>The language names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a language's word for "hello".</summary>
    /// <param name="name">The language name, in any case.</param>
    /// <param name="word">The opening word, when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string word) => Table.TryFind(name, out word);
}
