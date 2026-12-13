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
}
