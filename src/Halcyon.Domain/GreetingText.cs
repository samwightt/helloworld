using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text;
namespace Halcyon.Domain;

/// <summary>
/// The finished line of text a greeting is rendered to (a value object): never null and never
/// blank, so code downstream of rendering does not re-check it. Distinguishes "a greeting that has
/// been rendered" from any other string.
/// </summary>
public sealed record GreetingText : NonBlankValue
{
    /// <summary>The longest rendered line: the longest salutation and recipient with the longest separator and terminator between and after them.</summary>
    public const int LongestLine = (2 * TextRules.LongestText) + (2 * Rendering.PunctuationMark.LongestMark);

    /// <summary>The rules a rendered line must satisfy: the standard ones and the line-sized limit.</summary>
    private static readonly TextRuleSet Limits = TextRuleSet.BoundedTo(LongestLine);

    /// <summary>Creates greeting text.</summary>
    /// <param name="text">The rendered line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty or only whitespace.</exception>
    public GreetingText(string text) : base(text, Limits)
    {
    }

    /// <summary>
    /// Names finished text as greeting text, so code that has just put a line together says what
    /// it is making ("this line, as greeting text") and the rule that a rendered line is never
    /// blank is applied at one named point.
    /// </summary>
    /// <param name="line">The finished line.</param>
    /// <returns>Greeting text holding <paramref name="line"/>, trimmed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="line"/> is empty or only whitespace.</exception>
    public static GreetingText Of(string line) => new(line);
}
