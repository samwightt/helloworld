using Halcyon.Domain.Patterns;

namespace Halcyon.Domain;

/// <summary>
/// The rule that defines non-blank text in the domain: it must be present and contain something
/// other than whitespace, and it is stored trimmed. Held in one place so the rule can be read,
/// tested and changed apart from the value objects that apply it.
/// </summary>
internal static class NonBlankText
{
    /// <summary>The rules, in the order they apply: the text must be present before it can be trimmed.</summary>
    private static readonly Chain<ITextRule> Rules = Chain<ITextRule>.Of([TextRules.NotBlank, TextRules.Trimmed]);

    /// <summary>Checks that text is not blank and trims it.</summary>
    /// <param name="value">The raw text.</param>
    /// <returns><paramref name="value"/> without surrounding whitespace.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    public static string Normalize(string value) =>
        Rules.Fold<string?>(value, static (text, rule) => rule.Apply(text))!;
}
