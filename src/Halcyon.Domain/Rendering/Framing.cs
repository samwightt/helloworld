using Halcyon.Domain.Rendering.Templates;
using Halcyon.Domain.Text;
namespace Halcyon.Domain.Rendering;

/// <summary>
/// The fixed text that frames a line: the separator that goes between its two pieces and the
/// terminator that ends it (a value object). Punctuation used to keep the separator and terminator as loose
/// fields and each line was handed both; as a pair of its own, the framing is passed around and
/// compared as one thing and it alone knows the order in which the two are applied.
/// </summary>
internal sealed record Framing
{
    /// <summary>Creates a framing from its separator and terminator.</summary>
    /// <param name="separator">Goes between the two pieces of a line.</param>
    /// <param name="terminator">Ends the line.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    private Framing(Separator separator, Terminator terminator)
    {
        Separator = Argument.NotNull(separator, typeof(Framing));
        Terminator = Argument.NotNull(terminator, typeof(Framing));
    }

    /// <summary>Frames lines with the given texts.</summary>
    /// <param name="separator">Text placed between the two pieces; may be empty.</param>
    /// <param name="terminator">Text placed after the second piece; may be empty.</param>
    /// <returns>The framing of <paramref name="separator"/> and <paramref name="terminator"/>.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static Framing Of(string separator, string terminator) => new(new Separator(separator), new Terminator(terminator));

    /// <summary>
    /// The domain's default framing, a comma and space between the pieces and an exclamation mark
    /// at the end. Declared on the framing it describes, so the default is defined where the
    /// separator/terminator pairing is, and punctuation just asks for it.
    /// </summary>
    /// <returns>The framing with separator <c>", "</c> and terminator <c>"!"</c>.</returns>
    public static Framing Standard() => new(Separator.CommaSpace(), Terminator.ExclamationMark());

    /// <summary>Goes between the two pieces of a line.</summary>
    public Separator Separator { get; }

    /// <summary>Ends the line.</summary>
    public Terminator Terminator { get; }

    /// <summary>Frames two pieces: the first, the separator, the second, then the terminator.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <returns>The framed text.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    /// <summary>Words the framing for a message.</summary>
    /// <returns>For example <c>separator ", " and terminator "!"</c>, with any unprintable character shown as a dot.</returns>
    public string Describe() =>
        $"separator \"{Text.Lines.LineText.Verbatim(Separator.Text, QuotedLength)}\" and terminator \"{Text.Lines.LineText.Verbatim(Terminator.Text, QuotedLength)}\"";

    /// <summary>The most visible characters of a mark <see cref="Describe"/> quotes.</summary>
    private const int QuotedLength = 20;

    public string Frame(string first, string second) => Terminator.End(Separator.Join(first, second));

    /// <summary>
    /// Frames a ready-made pair of pieces. The overload that takes <see cref="LineParts"/> is the
    /// one lines use, so the pieces travel together and are validated once instead of being
    /// unpacked into two strings by every caller.
    /// </summary>
    /// <param name="parts">The pieces to frame.</param>
    /// <returns>The first piece, the separator, the second piece, then the terminator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parts"/> is <see langword="null"/>.</exception>
    public string Frame(LineParts parts) => Template.Fill(parts);

    /// <summary>The shape of a line framed by this framing, taken from <see cref="LineTemplatePool"/> by the separator and terminator it holds, so equal framings share one template and give equal lines.</summary>
    private LineTemplate Template => LineTemplatePool.Shared.Framed(Separator, Terminator);

    /// <summary>
    /// Puts two pieces together as a <see cref="PunctuatedLine"/> framed by this framing. The
    /// framing is what a line is framed with, so it, not the punctuation that merely holds it,
    /// says how a line is made from it.
    /// </summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <returns>The line of <paramref name="first"/> and <paramref name="second"/> framed by this framing.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public PunctuatedLine LineOf(string first, string second) => PunctuatedLine.Of(first, second, this);

    /// <summary>
    /// Puts two validated domain values together as a <see cref="PunctuatedLine"/>. The typed
    /// counterpart of <see cref="LineOf(string, string)"/>: the framing is where values become the
    /// text a line is made of, so callers hand over a salutation and a recipient as they are.
    /// </summary>
    /// <param name="first">The value before the separator, e.g. a <see cref="Salutation"/>.</param>
    /// <param name="second">The value between the separator and the terminator, e.g. a <see cref="Recipient"/>.</param>
    /// <returns>The line of the two values framed by this framing.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public PunctuatedLine LineOf(NonBlankValue first, NonBlankValue second)
    {
        return PunctuatedLine.Of(LineParts.Of(first, second), this);
    }

    /// <summary>
    /// Frames a whole greeting as a <see cref="PunctuatedLine"/>: its salutation, then its
    /// recipient. Which parts of a greeting make up its line, and in what order, is decided here
    /// with the framing rather than by each renderer reaching into the greeting.
    /// </summary>
    /// <param name="greeting">The greeting to frame.</param>
    /// <returns>The line of the greeting's salutation and recipient framed by this framing.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public PunctuatedLine LineFor(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), $"There is no greeting to frame with the {Describe()}.");
        }

        return PunctuatedLine.Of(greeting.ToLineParts(), this);
    }
}
