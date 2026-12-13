using Halcyon.Domain.Patterns.Sequencing;
using System.Text;
using Halcyon.Domain.Patterns;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>
/// The shape of a finished line as an ordered chain of <see cref="ILineToken"/>s (an Interpreter
/// for a tiny line language): first part, separator, second part, terminator. Where the line used
/// to be put together by a call chain that bounced between the separator, the terminator, the
/// parts and the framing, the order of its pieces is now one list that can be read, tested and
/// extended in one place, and filling it is a single fold.
/// </summary>
internal sealed class LineTemplate
{
    /// <summary>The tokens, in the order they appear in the line.</summary>
    private readonly Chain<ILineToken> _tokens;

    /// <summary>Creates a template over a chain of tokens.</summary>
    /// <param name="tokens">The tokens, in order.</param>
    private LineTemplate(Chain<ILineToken> tokens) => _tokens = tokens;

    /// <summary>Makes a template from tokens.</summary>
    /// <param name="tokens">The tokens, in the order they appear in the line.</param>
    /// <returns>A template over a copy of <paramref name="tokens"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="tokens"/> or one of its elements is <see langword="null"/>.</exception>
    public static LineTemplate Of(IEnumerable<ILineToken> tokens) => new(Chain<ILineToken>.Of(Argument.NotNull(tokens)));

    /// <summary>Makes the template for a framed line: first part, separator, second part, terminator.</summary>
    /// <param name="separator">Goes between the two parts.</param>
    /// <param name="terminator">Ends the line.</param>
    /// <returns>The template of a line framed by <paramref name="separator"/> and <paramref name="terminator"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static LineTemplate Framed(Separator separator, Terminator terminator) =>
        Of(
        [
            LineTokens.First,
            LineTokens.Literal(Argument.NotNull(separator).Text),
            LineTokens.Second,
            LineTokens.Literal(Argument.NotNull(terminator).Text),
        ]);

    /// <summary>Fills the template from the parts of a line.</summary>
    /// <param name="parts">The parts to put in the slots.</param>
    /// <returns>The finished line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parts"/> is <see langword="null"/>.</exception>
    public string Fill(LineParts parts)
    {
        Argument.NotNull(parts);
        return _tokens.Fold(new StringBuilder(), (line, token) => token.AppendTo(line, parts)).ToString();
    }
}
