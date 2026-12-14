using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Text;

/// <summary>
/// An immutable, ordered set of <see cref="ITextRule"/>s applied to text as one rule (a Composite
/// over a <see cref="Chain{TLink}"/>). It owns two things the individual rules cannot: the order
/// they run in, and the promise every rule makes to the next, that text handed to it comes back as
/// text. A rule that drops present text is named in the failure instead of surfacing later as a
/// null where text was expected.
/// </summary>
internal sealed class TextRuleSet
{
    /// <summary>The rules, in the order they apply.</summary>
    private readonly Chain<ITextRule> _rules;

    /// <summary>The domain's standard rules: text must be present and not blank, is trimmed, and must then stay on one line.</summary>
    public static TextRuleSet Standard { get; } = Of([TextRules.NotBlank, TextRules.Trimmed, TextRules.SingleLine, TextRules.Printable]);

    /// <summary>Creates a set over rules that have already been chained.</summary>
    /// <param name="rules">The rules, in order.</param>
    private TextRuleSet(Chain<ITextRule> rules) => _rules = rules;

    /// <summary>Makes a set from rules.</summary>
    /// <param name="rules">The rules, in the order they apply; may be empty.</param>
    /// <returns>A set over a copy of <paramref name="rules"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> or one of its elements is <see langword="null"/>.</exception>
    public static TextRuleSet Of(IEnumerable<ITextRule> rules) => new(Chain<ITextRule>.Of(Argument.NotNull(rules)));

    /// <summary>Copies the set with one more rule at the end.</summary>
    /// <param name="rule">The rule to add.</param>
    /// <returns>A new set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rule"/> is <see langword="null"/>.</exception>
    public TextRuleSet Then(ITextRule rule) => new(_rules.Then(rule));

    /// <summary>Runs text through every rule in order.</summary>
    /// <param name="text">The raw text.</param>
    /// <returns>The text after the last rule.</returns>
    /// <exception cref="ArgumentNullException">The text is still missing after the last rule; the parameter is named "value".</exception>
    /// <exception cref="ArgumentException">A rule refuses the text.</exception>
    /// <exception cref="InvalidOperationException">A rule returns no text for text it was given.</exception>
    public string Apply(string? text)
    {
        var result = text;
        for (var position = 0; position < _rules.Links.Count; position++)
        {
            result = Step(result, _rules.Links[position], Place(position));
        }

        ArgumentNullException.ThrowIfNull(result, "value");
        return result;
    }

    /// <summary>Says where a rule stands in this set, for failure messages.</summary>
    /// <param name="position">The rule's zero-based position.</param>
    /// <returns>"rule 2 of 3", or "the only rule" when the set holds just one.</returns>
    private string Place(int position)
    {
        if (_rules.Links.Count == 1)
        {
            return "the only rule";
        }

        return $"rule {position + 1} of {_rules.Links.Count}";
    }

    /// <summary>Applies one rule and checks it kept the text it was given.</summary>
    /// <param name="current">The text so far.</param>
    /// <param name="rule">The rule to apply.</param>
    /// <param name="place">Where the rule stands in the set, such as "rule 2 of 3", for the failure message.</param>
    /// <returns>The text after <paramref name="rule"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="rule"/> returns nothing for present text.</exception>
    private static string? Step(string? current, ITextRule rule, string place)
    {
        var next = rule.Apply(current);
        if (current is not null && next is null)
        {
            throw Breach.Of($"The text rule {TypeNames.Of(rule)} ({place}) dropped the text it was given.").ToException();
        }

        return next;
    }
}
