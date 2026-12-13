namespace HelloWorld;

/// <summary>
/// An immutable string that is guaranteed to contain something other than
/// whitespace. Surrounding whitespace is trimmed. Shared by the domain value
/// objects so the rule lives in exactly one place.
/// </summary>
public sealed record NonBlankText
{
    /// <summary>The validated text, with surrounding whitespace removed.</summary>
    public string Value { get; }

    /// <summary>Creates a validated, trimmed text value.</summary>
    /// <param name="value">The raw text to validate and trim.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    public NonBlankText(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value.Trim();
    }

    /// <summary>Returns <see cref="Value"/>.</summary>
    public override string ToString() => Value;
}
