namespace HelloWorld;

/// <summary>
/// A valid, immutable greeting recipient. Construction is the only place the
/// "must have a name" rule is enforced, so holders of a Recipient never re-check it.
/// </summary>
public sealed record Recipient
{
    public static Recipient World { get; } = new("World");

    public string Name { get; }

    public Recipient(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public override string ToString() => Name;
}
