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
        First = Argument.NotNull(first);
        Second = Argument.NotNull(second);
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
        Of(Argument.NotNull(first).ToString(), Argument.NotNull(second).ToString());

    /// <summary>Joins the two pieces with a separator between them, without ending the line.</summary>
    /// <param name="separator">The text that goes between the pieces.</param>
    /// <returns>The first piece, the separator, then the second piece.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="separator"/> is <see langword="null"/>.</exception>
    public string JoinedBy(Separator separator) => Argument.NotNull(separator).Join(First, Second);

    /// <summary>Puts the pieces together with a framing's separator and terminator.</summary>
    /// <param name="framing">Says what goes between and after the pieces.</param>
    /// <returns>The framed text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="framing"/> is <see langword="null"/>.</exception>
    public string FramedBy(Framing framing) => Argument.NotNull(framing).Frame(this);
}
