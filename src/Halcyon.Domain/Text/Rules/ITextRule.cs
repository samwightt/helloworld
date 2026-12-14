namespace Halcyon.Domain.Text.Rules;

/// <summary>
/// One step in the rule that makes text acceptable to the domain (a Strategy): it either refuses the
/// text or hands back a changed version of it. Rules are applied in a fixed order by
/// <see cref="NonBlankText"/>, so each concern ("must not be blank", "is stored trimmed") is a small
/// object that can be understood, tested and reordered alone instead of a line inside one method.
/// </summary>
internal interface ITextRule
{
    /// <summary>Applies the rule to text.</summary>
    /// <param name="text">The text so far; <see langword="null"/> until a rule has proved it present.</param>
    /// <returns>The text after this rule.</returns>
    /// <exception cref="ArgumentNullException">The rule requires text and <paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The rule refuses <paramref name="text"/>.</exception>
    string? Apply(string? text);
}
