namespace HelloWorld.Domain;

/// <summary>
/// One line of text as it is put together from two pieces and the punctuation around them (a value
/// object): the first piece, the separator, the second piece, then the terminator. The assembly
/// used to be an expression inside <see cref="Punctuation"/> that nothing could name or inspect;
/// as a type of its own the line knows its parts and how they join, and punctuation only has to
/// say which parts it contributes.
/// </summary>
internal sealed record PunctuatedLine
{
    /// <summary>The text before the separator.</summary>
    private readonly string _first;

    /// <summary>The text between the separator and the terminator.</summary>
    private readonly string _second;

    /// <summary>The fixed text that joins and ends the pieces.</summary>
    private readonly Framing _framing;

    /// <summary>Creates a line from its pieces and punctuation.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <param name="framing">The separator and terminator that frame the pieces.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private PunctuatedLine(string first, string second, Framing framing)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(framing);
        _first = first;
        _second = second;
        _framing = framing;
    }

    /// <summary>Puts a line together from two pieces and the punctuation that joins and ends them.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <param name="framing">The separator and terminator that frame the pieces.</param>
    /// <returns>The line made of the pieces and framing.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static PunctuatedLine Of(string first, string second, Framing framing) =>
        new(first, second, framing);

    /// <summary>The finished text, as the framing puts the two pieces together.</summary>
    public string Text => _framing.Frame(_first, _second);

    /// <summary>
    /// Promotes the finished line to <see cref="GreetingText"/>, so the step from "a line has been
    /// assembled" to "this is text a greeting rendered to" is a named operation of the line itself
    /// and the non-blank rule is applied at that one point.
    /// </summary>
    /// <returns>The line's <see cref="Text"/> as greeting text.</returns>
    /// <exception cref="ArgumentException">The line is empty or only whitespace.</exception>
    public GreetingText ToGreetingText() => GreetingText.Of(Text);

    /// <inheritdoc />
    public override string ToString() => Text;
}
