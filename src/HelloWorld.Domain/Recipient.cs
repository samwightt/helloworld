namespace HelloWorld.Domain;

/// <summary>
/// A valid, immutable greeting recipient. Its name is non-blank (see
/// <see cref="NonBlankValue"/>), so holders of a Recipient never re-check it.
/// </summary>
public sealed record Recipient : NonBlankValue
{
    /// <summary>The default recipient, "World".</summary>
    public static Recipient World { get; } = new("World");

    /// <summary>Creates a recipient with the given name.</summary>
    /// <param name="name">The recipient's name; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or only whitespace.</exception>
    public Recipient(string name) : base(name)
    {
    }

    /// <summary>The recipient's name, trimmed and never blank.</summary>
    public string Name => Value;
}
