namespace HelloWorld;

/// <summary>
/// An immutable string that is guaranteed to contain something other than
/// whitespace. Surrounding whitespace is trimmed. Shared by the domain value
/// objects so the rule lives in exactly one place.
/// </summary>
public sealed record NonBlankText
{
    public string Value { get; }

    public NonBlankText(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value.Trim();
    }

    public override string ToString() => Value;
}
