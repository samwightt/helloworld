using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Domain.Text.Rules;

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
    public static TextRuleSet Standard { get; } = Of([TextRules.NotBlank, TextRules.Trimmed, TextRules.Composed, TextRules.SingleLine, TextRules.Printable]);

    /// <summary>The standard rules plus a length limit: for a name, a salutation or a line, which are a word or a few, not a document. Messages (which may be long) use <see cref="Standard"/>.</summary>
    public static TextRuleSet Short { get; } = Standard.Then(TextRules.Bounded);

    /// <summary>The standard rules plus a length limit of the caller's choosing.</summary>
    /// <param name="limit">The most characters a value may have; positive.</param>
    /// <returns>A rule set that applies <see cref="Standard"/> and then refuses text over <paramref name="limit"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    public static TextRuleSet BoundedTo(int limit) => Standard.Then(TextRules.AtMost(limit));

    /// <summary>Creates a set over rules that have already been chained.</summary>
    /// <param name="rules">The rules, in order.</param>
    private TextRuleSet(Chain<ITextRule> rules) => _rules = OfDistinctKinds(rules);

    /// <summary>The most rules one set may hold; every value is passed through all of them.</summary>
    public const int MostRules = 8;

    /// <summary>
    /// Checks that no kind of rule appears twice. Rules are tied to the text they are applied to,
    /// so a repeat is a mistake in how the set was put together. This is checked here, not with the
    /// layer-order helpers, and the breach is built only when a repeat is found: a breach validates
    /// its own message with the standard rule set, so building one while the standard set is
    /// still being created would make the set wait on itself.
    /// </summary>
    /// <param name="rules">The rules, in order.</param>
    /// <returns><paramref name="rules"/>, once checked.</returns>
    /// <exception cref="InvalidOperationException">The set holds more than <see cref="MostRules"/> rules, or two rules are of the same type or share a name; the message says which and lists the set.</exception>
    private static Chain<ITextRule> OfDistinctKinds(Chain<ITextRule> rules)
    {
        if (rules.Links.Count > MostRules)
        {
            throw Breach.Of($"A text rule set holds at most {MostRules} rules, since every value passes through all of them. This one has {rules.Links.Count}. Rules: {rules.Describe()}.").ToException();
        }

        var repeated = new Offenders();
        repeated.AddEach(rules.Links.GroupBy(rule => rule.GetType()).Where(group => group.Count() > 1).Select(group => group.Key), static type => TypeNames.Of(type));
        if (repeated.Count > 0)
        {
            repeated.Report(() => Breach.Of("A text rule set may hold each kind of rule once, or the text is treated twice."), "Repeated", () => $"Rules: {rules.Describe()}.");
        }

        var alike = new Offenders();
        alike.AddEach(rules.Links.GroupBy(rule => Explanations.Of(rule)).Where(group => group.Count() > 1).Select(group => group.Key), static name => name);
        if (alike.Count > 0)
        {
            alike.Report(() => Breach.Of("Each text rule must have a name of its own, or a failure cannot say which one it means."), "Same name", () => $"Rules: {rules.Describe()}.");
        }

        return rules;
    }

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
            result = Step(result, position);
        }

        if (result is null)
        {
            throw Absence.Of<string>("value", typeof(TextRuleSet));
        }
        return result;
    }

    /// <summary>Lists the rules in the order they are applied, in the words a failure message uses.</summary>
    /// <returns>The rules' names joined with " > ", such as "NotBlank > Trimmed"; "no layers" for an empty set.</returns>
    public string Describe() => _rules.Describe();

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
    /// <param name="position">Which rule to apply, counted from zero; the rule's place in the set is only worded if it fails.</param>
    /// <returns>The text after the rule at <paramref name="position"/>.</returns>
    /// <exception cref="ArgumentException">The rule refuses the text; the message says which rule, where it stands, and why, and the rule's own failure is the cause.</exception>
    /// <exception cref="InvalidOperationException">The rule returns nothing for present text.</exception>
    private string? Step(string? current, int position)
    {
        var rule = _rules.Links[position];
        string? next;
        try
        {
            next = rule.Apply(current);
        }
        catch (ArgumentException failure) when (failure is not ArgumentNullException)
        {
            throw new ArgumentException($"The text rule {Explanations.Of(rule)} ({Place(position)}) refused the text: {ArgumentFailures.Reason(failure)}", failure.ParamName, failure);
        }

        if (current is not null && next is null)
        {
            throw Breach.Of($"The text rule {Explanations.Of(rule)} ({Place(position)}) dropped the text it was given. Rules: {Describe()}.").ToException();
        }

        return next;
    }
}
