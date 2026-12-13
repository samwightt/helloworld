namespace HelloWorld.Domain;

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
    public Punctuation(string separator, string terminator)
    {
        ArgumentNullException.ThrowIfNull(separator);
        ArgumentNullException.ThrowIfNull(terminator);
        Separator = separator;
        Terminator = terminator;
    }

    /// <summary>Text placed between the salutation and the recipient.</summary>
    public string Separator { get; }

    /// <summary>Text placed after the recipient.</summary>
    public string Terminator { get; }
}
