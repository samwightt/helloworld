namespace HelloWorld.Domain;

/// <summary>
/// Base for domain value objects that are a single non-blank piece of text
/// (<see cref="Recipient"/>, <see cref="Salutation"/>, ...). Owns the one
/// "not blank, trimmed" validation rule, the string rendering and value
/// equality, so subclasses only add their own vocabulary and behaviour.
/// </summary>
public abstract record NonBlankValue
{
    /// <summary>The validated, trimmed text this value object holds.</summary>
    private readonly string _value;

    /// <summary>Validates and stores the given text.</summary>
    /// <param name="value">The raw text; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    protected NonBlankValue(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value.Trim();
    }

    /// <summary>The validated text, trimmed and never blank.</summary>
    protected string Value => _value;

    /// <summary>Returns the held text.</summary>
    public sealed override string ToString() => Value;
}
