using Halcyon.Domain.Text.Casing;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The named letter cases a user may pick with <c>--case</c>, each a rule for rewriting a word.</summary>
internal static class GreetingCases
{
    /// <summary>The cases, in the order they are listed in messages; the rewriting rules themselves are the domain's <see cref="LetterCases"/>.</summary>
    private static readonly NamedTable<Func<string, string>> Table = new(
        ("upper", LetterCases.Upper),
        ("lower", LetterCases.Lower),
        ("title", LetterCases.Title),
        ("swap", LetterCases.Swap),
        ("mocking", LetterCases.Mocking),
        ("snake", LetterCases.Snake),
        ("kebab", LetterCases.Kebab),
        ("camel", LetterCases.Camel),
        ("pascal", LetterCases.Pascal),
        ("reverse", LetterCases.Reverse),
        ("sentence", LetterCases.Sentence),
        ("train", LetterCases.Train));

    /// <summary>The case names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the rewriting rule a case name stands for.</summary>
    /// <param name="name">The case name, in any case.</param>
    /// <param name="rule">The rule, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<string, string> rule) => Table.TryFind(name, out rule);
}
