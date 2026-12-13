namespace HelloWorld;

/// <summary>
/// Base for domain value objects that are a single non-blank piece of text
/// (<see cref="Recipient"/>, <see cref="Salutation"/>, ...). Owns the wrapped
/// <see cref="NonBlankText"/>, its string rendering and its value equality, so
/// subclasses only add their own vocabulary and behaviour.
/// </summary>
public abstract record NonBlankValue
{
    /// <summary>The validated, trimmed text this value object wraps.</summary>
    private readonly NonBlankText _text;

    /// <summary>Validates and wraps the given text.</summary>
    /// <param name="value">The raw text; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    protected NonBlankValue(string value) => _text = new NonBlankText(value);

    /// <summary>The validated text, trimmed and never blank.</summary>
    protected string Value => _text.Value;

    /// <summary>Returns the wrapped text.</summary>
    public sealed override string ToString() => Value;
}
