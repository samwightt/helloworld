using Halcyon.Domain.Patterns.Sequencing;
using System.Text;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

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
    /// <summary>The breach of a template that puts a slot in the line twice.</summary>
    private static readonly Breach SlotRepeated = Breach.Of("A line template may use each slot once.");

    /// <summary>The tokens, in the order they appear in the line.</summary>
    private readonly Chain<ILineToken> _tokens;

    /// <summary>Creates a template over a chain of tokens.</summary>
    /// <param name="tokens">The tokens, in order.</param>
    private LineTemplate(Chain<ILineToken> tokens) => _tokens = tokens;

    /// <summary>Makes a template from tokens.</summary>
    /// <param name="tokens">The tokens, in the order they appear in the line.</param>
    /// <returns>A template over a compacted copy of <paramref name="tokens"/>: adjacent fixed text is joined and empty text dropped, which cannot change any line it fills.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="tokens"/> or one of its elements is <see langword="null"/>.</exception>
    public static LineTemplate Of(IEnumerable<ILineToken> tokens) => new(Chain<ILineToken>.Of(LineTokens.Compact(UsingEachSlotOnce(Chain<ILineToken>.Of(Argument.NotNull(tokens))).Links)));

    /// <summary>Checks that neither part is placed in the line more than once, naming every slot that is.</summary>
    /// <param name="tokens">The chained tokens.</param>
    /// <returns><paramref name="tokens"/>, unchanged.</returns>
    /// <exception cref="InvalidOperationException">A slot appears more than once; the message names each repeated slot.</exception>
    private static Chain<ILineToken> UsingEachSlotOnce(Chain<ILineToken> tokens)
    {
        var offenders = new Offenders();
        foreach (var (name, slot) in LineTokens.Slots)
        {
            offenders.Add(Occurrences(tokens, slot) > 1, name);
        }

        offenders.Report(SlotRepeated, "Repeated");
        return tokens;
    }

    /// <summary>Counts how often a token is placed in a chain.</summary>
    /// <param name="tokens">The chain to search.</param>
    /// <param name="token">The token to count, compared by identity.</param>
    /// <returns>How many links of <paramref name="tokens"/> are <paramref name="token"/>.</returns>
    private static int Occurrences(Chain<ILineToken> tokens, ILineToken token) =>
        tokens.Links.Count(link => ReferenceEquals(link, token));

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
        return _tokens.Fold(new StringBuilder(LengthFor(parts)), (line, token) => token.AppendTo(line, parts)).ToString();
    }

    /// <summary>Totals what every token will append, so the line is allocated once at its final size and never regrown.</summary>
    /// <param name="parts">The parts the line is being made from.</param>
    /// <returns>The length of the finished line.</returns>
    private int LengthFor(LineParts parts) => _tokens.Fold(0, (length, token) => length + token.LengthFor(parts));
}
