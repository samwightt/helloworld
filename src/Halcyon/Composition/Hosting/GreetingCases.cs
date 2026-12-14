using System.Globalization;

namespace Halcyon.Composition.Hosting;

/// <summary>The named letter cases a user may pick with <c>--case</c>, each a rule for rewriting a word.</summary>
internal static class GreetingCases
{
    /// <summary>The cases by name, compared without regard to case.</summary>
    private static readonly Dictionary<string, Func<string, string>> Rules = new(StringComparer.OrdinalIgnoreCase)
    {
        ["upper"] = text => text.ToUpperInvariant(),
        ["lower"] = text => text.ToLowerInvariant(),
        ["title"] = text => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant()),
    };

    /// <summary>The case names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = ["upper", "lower", "title"];

    /// <summary>Finds the rewriting rule a case name stands for.</summary>
    /// <param name="name">The case name, in any case.</param>
    /// <param name="rule">The rule, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<string, string> rule)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name), "There is no case name to look up.");
        }

        return Rules.TryGetValue(name, out rule!);
    }
}
