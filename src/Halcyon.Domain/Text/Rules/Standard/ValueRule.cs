using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>
/// Template Method for a rule that acts on text that is there. It settles the one question every such
/// rule used to answer for itself, "what if there is no text?", and hands the rest to
/// <see cref="Transform"/>, so a rule says only what it does to real text.
/// </summary>
internal abstract class ValueRule : Named, ITextRule
{
    /// <summary>What to do when there is no text.</summary>
    private readonly MissingText _whenMissing;

    /// <summary>Makes a rule with a name and a policy for missing text.</summary>
    /// <param name="name">The name failures use to say which rule spoke.</param>
    /// <param name="whenMissing">What to do when there is no text.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="whenMissing"/> is not a defined policy.</exception>
    protected ValueRule(string name, MissingText whenMissing) : base(name)
    {
        if (!Enum.IsDefined(whenMissing))
        {
            throw new ArgumentOutOfRangeException(nameof(whenMissing), whenMissing, "The policy for missing text is not one this rule knows.");
        }
        _whenMissing = whenMissing;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">There is no text and the rule refuses missing text.</exception>
    /// <exception cref="InvalidOperationException"><see cref="Transform"/> returned null for present text.</exception>
    public string? Apply(string? text)
    {
        if (text is not null)
        {
            return Transform(text) ?? throw Breach.Of($"The text rule {Explain()} returned no text for text it was given.").ToException();
        }

        return _whenMissing switch
        {
            MissingText.PassOn => null,
            MissingText.Judge => WhenMissing(),
            _ => throw Absence.Of<string>("value", GetType()),
        };
    }

    /// <summary>Decides what to do about missing text; only reached by rules that chose <see cref="MissingText.Judge"/>.</summary>
    /// <returns>The text to hand on in place of the missing text, or null to hand on nothing.</returns>
    protected virtual string? WhenMissing() => throw Absence.Of<string>("value", GetType());

    /// <summary>Acts on text that is present.</summary>
    /// <param name="text">The text; never null.</param>
    /// <returns>The text the next rule should see; a rule that has nothing to give back must throw instead of returning null.</returns>
    protected abstract string Transform(string text);
}
