namespace HelloWorld;

/// <summary>
/// A valid, immutable greeting recipient. Its name is a <see cref="NonBlankText"/>,
/// so holders of a Recipient never re-check it.
/// </summary>
public sealed record Recipient
{
    private readonly NonBlankText _name;

    public static Recipient World { get; } = new("World");

    public Recipient(string name) => _name = new NonBlankText(name);

    public string Name => _name.Value;

    public override string ToString() => Name;
}
