using Halcyon.Domain.Rendering.Renderers;
using Halcyon.Domain.Text;
namespace Halcyon.Domain.Rendering;

/// <summary>
/// The punctuation that joins and closes a greeting: the text between the salutation and the
/// recipient, and the text that ends the line (a value object). Naming the pair keeps the two
/// strings from being passed around, and mixed up, as bare arguments.
/// </summary>
public sealed record Punctuation
{
    /// <summary>Creates punctuation from its two pieces.</summary>
    /// <param name="separator">Text placed between the salutation and the recipient.</param>
    /// <param name="terminator">Text placed after the recipient.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public Punctuation(string separator, string terminator) : this(Framing.Of(separator, terminator))
    {
    }

    /// <summary>Creates punctuation around a ready-made framing, the one place it is stored.</summary>
    /// <param name="framing">The separator and terminator that frame each line.</param>
    private Punctuation(Framing framing) => _framing = framing;

    /// <summary>The separator and terminator that frame each line.</summary>
    private readonly Framing _framing;

    /// <summary>
    /// The domain's default punctuation, a comma and space between the parts and an exclamation mark
    /// at the end, so the default belongs to the concept rather than to whichever layout needs it.
    /// </summary>
    /// <returns>Punctuation with separator <c>", "</c> and terminator <c>"!"</c>.</returns>
    public static Punctuation Standard() => new(Framing.Standard());

    /// <summary>
    /// Hands out the renderer that applies this punctuation to whole greetings. Punctuation is the
    /// one place that knows what it is made of, so it, rather than each caller, decides how a
    /// renderer is made from it (a seam for rendering variations to be introduced later without
    /// changing callers).
    /// </summary>
    /// <returns>A guarded, checked <see cref="IGreetingRenderer"/> that frames greetings with this punctuation.</returns>
    internal IGreetingRenderer ToRenderer() => RendererStack.Safe(GreetingRenderer.Using(this));

    /// <summary>Text placed between the salutation and the recipient.</summary>
    public string Separator => _framing.Separator.Text;

    /// <summary>Text placed after the recipient.</summary>
    public string Terminator => _framing.Terminator.Text;

    /// <summary>Joins two pieces of text with this punctuation: the first, the separator, the second, then the terminator.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <returns>The punctuated text, e.g. <c>Hello, World!</c> for <c>", "</c>, <c>"!"</c> and the pieces Hello and World.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public string Apply(string first, string second) => LineOf(first, second).Text;

    /// <summary>
    /// Puts two pieces of text together as a <see cref="PunctuatedLine"/> using this punctuation's
    /// separator and terminator. The punctuation is the one place that knows which of its parts
    /// frame a line, so callers get the line as an object and need not pick the separator and terminator themselves.
    /// </summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <returns>The line of <paramref name="first"/> and <paramref name="second"/> framed by this punctuation.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    internal PunctuatedLine LineOf(string first, string second) =>
        _framing.LineOf(first, second);

    /// <summary>
    /// Puts two validated domain values together as a <see cref="PunctuatedLine"/>. The typed
    /// counterpart of <see cref="LineOf(string, string)"/>: a salutation and a recipient are handed
    /// over as they are, and it is here, once, that they become the text the line is made of.
    /// </summary>
    /// <param name="first">The value before the separator, e.g. a <see cref="Salutation"/>.</param>
    /// <param name="second">The value between the separator and the terminator, e.g. a <see cref="Recipient"/>.</param>
    /// <returns>The line of the two values framed by this punctuation.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    internal PunctuatedLine LineOf(NonBlankValue first, NonBlankValue second) =>
        _framing.LineOf(first, second);

    /// <summary>Frames a whole greeting as a line with this punctuation.</summary>
    /// <param name="greeting">The greeting to frame.</param>
    /// <returns>The line of the greeting's salutation and recipient.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    internal PunctuatedLine LineFor(Greeting greeting) => _framing.LineFor(greeting);

    /// <summary>
    /// Renders a whole greeting as text with this punctuation. The punctuation already frames the
    /// greeting's line, so promoting that line to <see cref="GreetingText"/> is its operation too,
    /// and the renderer no longer chains the two steps itself.
    /// </summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The rendered text, e.g. the salutation, separator, recipient and terminator in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The joined line is blank.</exception>
    public GreetingText Render(Greeting greeting) => LineFor(greeting).ToGreetingText();

    /// <summary>
    /// Joins two validated domain values with this punctuation. The typed counterpart of
    /// <see cref="Apply(string, string)"/>: a greeting hands over its salutation and recipient as
    /// they are, instead of converting each to text itself before punctuating.
    /// </summary>
    /// <param name="first">The value before the separator, e.g. a <see cref="Salutation"/>.</param>
    /// <param name="second">The value between the separator and the terminator, e.g. a <see cref="Recipient"/>.</param>
    /// <returns>The punctuated text, e.g. <c>Hello, World!</c> for standard punctuation, Hello and World.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public string Apply(NonBlankValue first, NonBlankValue second)
    {
        return LineOf(first, second).Text;
    }

    /// <summary>
    /// Joins two validated domain values into finished <see cref="GreetingText"/>. The punctuation
    /// knows how a line is put together, so it, not each caller, turns the pieces into text that is
    /// known to be a real line.
    /// </summary>
    /// <param name="first">The value before the separator, e.g. a <see cref="Salutation"/>.</param>
    /// <param name="second">The value between the separator and the terminator, e.g. a <see cref="Recipient"/>.</param>
    /// <returns>The punctuated line, e.g. <c>Hello, World!</c> for standard punctuation, Hello and World.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The joined line is blank.</exception>
    public GreetingText Render(NonBlankValue first, NonBlankValue second) => LineOf(first, second).ToGreetingText();
}
