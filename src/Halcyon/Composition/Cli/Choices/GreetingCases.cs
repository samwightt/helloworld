using Halcyon.Domain.Text.Casing;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The named letter cases a user may pick with <c>--case</c>; the rules and their names belong to the domain's <see cref="LetterCases"/>.</summary>
internal static class GreetingCases
{
    /// <summary>The case names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => LetterCases.Names;

    /// <summary>Finds the rewriting rule a case name stands for.</summary>
    /// <param name="name">The case name, in any case.</param>
    /// <param name="rule">The rule, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<string, string> rule) => LetterCases.TryFind(name, out rule);
}
