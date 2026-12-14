using System.Text;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>
/// One piece of a <see cref="LineTemplate"/> (a Strategy for what a piece of a line contributes):
/// either fixed text, or a slot that is filled from the parts of the line being written. A token
/// knows what it appends, not where in the line it sits, so the shape of a line is stated once, as
/// the order of its tokens.
/// </summary>
internal interface ILineToken
{
    /// <summary>Appends this token's text to the line being built.</summary>
    /// <param name="line">The line so far.</param>
    /// <param name="parts">The parts the line is being made from.</param>
    /// <returns><paramref name="line"/>, with this token's text added.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    StringBuilder AppendTo(StringBuilder line, LineParts parts);

    /// <summary>Says how many characters this token will append, so the line can be allocated once at its final size.</summary>
    /// <param name="parts">The parts the line is being made from.</param>
    /// <returns>The length of the text <see cref="AppendTo"/> adds for <paramref name="parts"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parts"/> is <see langword="null"/>.</exception>
    int LengthFor(LineParts parts);

    /// <summary>Words this token as it would appear in a picture of the template.</summary>
    /// <returns>The fixed text itself for a literal, or the slot's name in braces such as "{first}".</returns>
    string Describe();
}
