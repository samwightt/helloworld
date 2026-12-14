namespace Halcyon.Domain.Rendering;

/// <summary>
/// One line of text as it is put together from two pieces and the punctuation around them (a value
/// object): the first piece, the separator, the second piece, then the terminator. The assembly
/// used to be an expression inside <see cref="Punctuation"/> that nothing could name or inspect;
/// as a type of its own the line knows its parts and how they join, and punctuation only has to
/// say which parts it contributes.
/// </summary>
internal sealed record PunctuatedLine
{
    /// <summary>The pieces the line is made of.</summary>
    private readonly LineParts _parts;

    /// <summary>The fixed text that joins and ends the pieces.</summary>
    private readonly Framing _framing;

    /// <summary>Creates a line from its pieces and punctuation.</summary>
    /// <param name="parts">The pieces the line is made of.</param>
    /// <param name="framing">The separator and terminator that frame the pieces.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private PunctuatedLine(LineParts parts, Framing framing)
    {
        _parts = Argument.NotNull(parts, typeof(PunctuatedLine));
        _framing = Argument.NotNull(framing, typeof(PunctuatedLine));
    }

    /// <summary>Puts a line together from two pieces and the punctuation that joins and ends them.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <param name="framing">The separator and terminator that frame the pieces.</param>
    /// <returns>The line made of the pieces and framing.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static PunctuatedLine Of(string first, string second, Framing framing) =>
        new(LineParts.Of(first, second), framing);

    /// <summary>Puts a line together from ready-made pieces and the punctuation that frames them.</summary>
    /// <param name="parts">The pieces the line is made of.</param>
    /// <param name="framing">The separator and terminator that frame the pieces.</param>
    /// <returns>The line made of the pieces and framing.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static PunctuatedLine Of(LineParts parts, Framing framing) => new(parts, framing);

    /// <summary>The finished text, as the framing puts the two pieces together.</summary>
    public string Text => _parts.FramedBy(_framing);

    /// <summary>
    /// Promotes the finished line to <see cref="GreetingText"/>, so the step from "a line has been
    /// assembled" to "this is text a greeting rendered to" is a named operation of the line itself
    /// and the non-blank rule is applied at that one point.
    /// </summary>
    /// <returns>The line's <see cref="Text"/> as greeting text.</returns>
    /// <exception cref="ArgumentException">The line is empty or only whitespace.</exception>
    public GreetingText ToGreetingText()
    {
        var text = Text;
        try
        {
            return GreetingText.Of(text);
        }
        catch (ArgumentException failure) when (failure is not ArgumentNullException)
        {
            throw new ArgumentException($"The line made from {Describe()} cannot be a greeting text: {Halcyon.Domain.Patterns.Diagnostics.ArgumentFailures.Reason(failure)}", failure.ParamName, failure);
        }
    }

    /// <summary>Words how the line was made, for the message of a line that cannot be used.</summary>
    /// <returns>The two parts and the framing, such as <c>"Hello" and "World" with separator ", " and terminator "!"</c>.</returns>
    public string Describe() => $"{_parts.Describe()} with {_framing.Describe()}";

    /// <inheritdoc />
    public override string ToString() => Text;
}
