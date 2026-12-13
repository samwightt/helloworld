namespace HelloWorld;

/// <summary>
/// A valid, immutable greeting recipient. Its name is a <see cref="NonBlankText"/>,
/// so holders of a Recipient never re-check it.
/// </summary>
public sealed record Recipient
{
    /// <summary>The validated name of the recipient.</summary>
    private readonly NonBlankText _name;

    /// <summary>The default recipient, "World".</summary>
    public static Recipient World { get; } = new("World");

    /// <summary>Creates a recipient with the given name.</summary>
    /// <param name="name">The recipient's name; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or only whitespace.</exception>
    public Recipient(string name) => _name = new NonBlankText(name);

    /// <summary>The recipient's name, trimmed and never blank.</summary>
    public string Name => _name.Value;

    /// <summary>Returns <see cref="Name"/>.</summary>
    public override string ToString() => Name;
}
