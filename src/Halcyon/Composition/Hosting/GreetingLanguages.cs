namespace Halcyon.Composition.Hosting;

/// <summary>The languages a user may pick with <c>--language</c>, each supplying its word for "hello".</summary>
internal static class GreetingLanguages
{
    /// <summary>The opening word of each language, compared by name without regard to case.</summary>
    private static readonly Dictionary<string, string> Words = new(StringComparer.OrdinalIgnoreCase)
    {
        ["english"] = "Hello",
        ["spanish"] = "Hola",
        ["french"] = "Bonjour",
        ["german"] = "Hallo",
        ["italian"] = "Ciao",
        ["portuguese"] = "Ol\u00e1",
        ["chinese"] = "\u4f60\u597d",
        ["vietnamese"] = "Xin ch\u00e0o",
        ["korean"] = "\uc548\ub155\ud558\uc138\uc694",
    };

    /// <summary>The language names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } =
        ["english", "spanish", "french", "german", "italian", "portuguese", "chinese", "vietnamese", "korean"];

    /// <summary>Finds a language's word for "hello".</summary>
    /// <param name="name">The language name, in any case.</param>
    /// <param name="word">The opening word, when the language is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a language.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string word)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name), "There is no language name to look up.");
        }

        return Words.TryGetValue(name, out word!);
    }
}
