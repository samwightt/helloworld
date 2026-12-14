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

    /// <summary>Normalizes a short value such as a name or a salutation: the standard rules, and not longer than <see cref="TextRules.LongestText"/>.</summary>
    /// <param name="value">The raw text.</param>
    /// <returns>The trimmed, composed, single-line, printable text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is blank, has a line break or unprintable character, is invalid Unicode, or is too long.</exception>
    public static string NormalizeShort(string value) =>
        TextRuleSet.Short.Apply(value);
}
