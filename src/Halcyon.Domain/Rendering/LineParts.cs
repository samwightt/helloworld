using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;
namespace Halcyon.Domain.Rendering;

/// <summary>
/// The two pieces a line is made of (a parameter object / value object): what comes before the
/// separator and what comes after it. A <see cref="PunctuatedLine"/> used to carry the two as loose
/// strings next to its framing, so "the pieces" was never a thing it could name; as a value of its
/// own it validates them once, is framed by a <see cref="Framing"/> in one call, and can be
/// built from either raw text or the validated domain values.
/// </summary>
internal sealed record LineParts
{
    /// <summary>Creates the pair of pieces.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text after the separator.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    private LineParts(string first, string second)
    {
        First = LineText.Require(first, TextRules.LongestText);
        Second = LineText.Require(second, TextRules.LongestText);
    }

    /// <summary>The text before the separator.</summary>
    public string First { get; }

    /// <summary>The text after the separator.</summary>
    public string Second { get; }

    /// <summary>Makes the pieces from raw text.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text after the separator.</param>
    /// <returns>The pair of pieces.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static LineParts Of(string first, string second) => new(first, second);

    /// <summary>Makes the pieces from two validated domain values, using their text.</summary>
    /// <param name="first">The value before the separator.</param>
    /// <param name="second">The value after the separator.</param>
    /// <returns>The pair of pieces.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static LineParts Of(NonBlankValue first, NonBlankValue second) =>
        Of(Present(first, nameof(first), "first").ToString(), Present(second, nameof(second), "second").ToString());

    /// <summary>Insists a value is present, naming which of the two parts of the line is missing.</summary>
    /// <param name="value">The value given for the part.</param>
    /// <param name="parameter">The parameter it was passed as.</param>
    /// <param name="place">Which part of the line it was for ("first" or "second").</param>
    /// <returns><paramref name="value"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>; the message says which part is missing.</exception>
    private static NonBlankValue Present(NonBlankValue? value, string parameter, string place) =>
        value ?? throw new ArgumentNullException(parameter, $"A line needs both of its parts, and the {place} part is missing.");

    /// <summary>Puts the pieces together with a framing's separator and terminator.</summary>
    /// <param name="framing">Says what goes between and after the pieces.</param>
    /// <returns>The framed text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="framing"/> is <see langword="null"/>.</exception>
    public string FramedBy(Framing framing) => Argument.NotNull(framing).Frame(this);

    /// <summary>Words the two parts for a message.</summary>
    /// <returns>For example <c>"Hello" and "World"</c>, each cut short past <see cref="QuotedLength"/> visible characters and with unprintable characters shown as dots.</returns>
    public string Describe() =>
        $"\"{LineText.Safely(First, QuotedLength)}\" and \"{LineText.Safely(Second, QuotedLength)}\"";

    /// <summary>The most visible characters of a part <see cref="Describe"/> quotes.</summary>
    private const int QuotedLength = 30;
}
