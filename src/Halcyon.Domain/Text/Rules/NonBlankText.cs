namespace Halcyon.Domain.Text.Rules;

/// <summary>
/// The rule that defines non-blank text in the domain: it must be present and contain something
/// other than whitespace, and it is stored trimmed. Held in one place so the rule can be read,
/// tested and changed apart from the value objects that apply it.
/// </summary>
internal static class NonBlankText
{
    /// <summary>Checks that text is not blank and trims it.</summary>
    /// <param name="value">The raw text.</param>
    /// <returns><paramref name="value"/> without surrounding whitespace.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    public static string Normalize(string value) =>
        TextRuleSet.Standard.Apply(value);

    /// <summary>Normalizes a value by the rules of its kind.</summary>
    /// <param name="value">The raw text.</param>
    /// <param name="rules">The rules for this kind of value.</param>
    /// <returns>The text after every rule.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="rules"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A rule refuses <paramref name="value"/>.</exception>
    public static string Normalize(string value, TextRuleSet rules) =>
        Argument.NotNull(rules).Apply(value);
}
