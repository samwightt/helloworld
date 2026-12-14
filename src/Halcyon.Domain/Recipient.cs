using Halcyon.Domain.Text;
namespace Halcyon.Domain;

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

    /// <summary>
    /// Has a greeter address this recipient. Lets the recipient be the subject of the sentence
    /// ("World, greeted by Hello") instead of callers pairing the two parts by hand.
    /// </summary>
    /// <param name="greeter">The greeter that composes the greeting.</param>
    /// <returns>The greeting <paramref name="greeter"/> produces for this recipient.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeter"/> is <see langword="null"/>; the message names the recipient.</exception>
    /// <exception cref="InvalidOperationException">The greeter produced no greeting; the message names the greeter and the recipient.</exception>
    public Greeting GreetedBy(IGreeter greeter)
    {
        if (greeter is null)
        {
            throw new ArgumentNullException(nameof(greeter), $"No greeter was given to greet \"{this}\".");
        }

        var greeting = greeter.Greet(this);
        return greeting ?? throw new InvalidOperationException($"{Halcyon.Domain.Text.TypeNames.Of(greeter)} produced no greeting for \"{this}\".");
    }
}
