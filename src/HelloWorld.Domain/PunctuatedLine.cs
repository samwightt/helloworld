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

    /// <summary>The fixed text between the two pieces.</summary>
    private readonly Affix _separator;

    /// <summary>The text between the separator and the terminator.</summary>
    private readonly string _second;

    /// <summary>The fixed text that ends the line.</summary>
    private readonly Affix _terminator;

    /// <summary>Creates a line from its pieces and punctuation.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="separator">The fixed text between the two pieces.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <param name="terminator">The fixed text that ends the line.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private PunctuatedLine(string first, Affix separator, string second, Affix terminator)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(separator);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(terminator);
        _first = first;
        _separator = separator;
        _second = second;
        _terminator = terminator;
    }

    /// <summary>Puts a line together from two pieces and the punctuation that joins and ends them.</summary>
    /// <param name="first">The text before the separator.</param>
    /// <param name="separator">The fixed text between the two pieces.</param>
    /// <param name="second">The text between the separator and the terminator.</param>
    /// <param name="terminator">The fixed text that ends the line.</param>
    /// <returns>The line made of the four parts.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static PunctuatedLine Of(string first, Affix separator, string second, Affix terminator) =>
        new(first, separator, second, terminator);

    /// <summary>The finished text: the first piece, the separator, the second piece, then the terminator.</summary>
    public string Text => _terminator.After(_separator.Between(_first, _second));

    /// <inheritdoc />
    public override string ToString() => Text;
}
