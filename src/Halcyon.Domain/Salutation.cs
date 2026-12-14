using Halcyon.Domain.Text;
namespace Halcyon.Domain;

/// <summary>
/// An immutable, valid opening word for a greeting ("Hello", "Howdy", ...).
/// As an <see cref="IGreeter"/>, a salutation greets a <see cref="Recipient"/> by
/// opening with itself, so it owns the knowledge of how to address one.
/// </summary>
public sealed record Salutation : NonBlankValue, IGreeter
{
    /// <summary>The default salutation, "Hello".</summary>
    public static Salutation Hello { get; } = new("Hello");

    /// <summary>Creates a salutation from the given word.</summary>
    /// <param name="text">The opening word; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty or only whitespace.</exception>
    public Salutation(string text) : base(text)
    {
    }

    /// <summary>Creates a greeting that opens with this salutation and addresses the recipient.</summary>
    /// <param name="recipient">Who is being greeted.</param>
    /// <returns>A <see cref="Greeting"/> made of this salutation and <paramref name="recipient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public Greeting Greet(Recipient recipient)
    {
        if (recipient is null)
        {
            throw new ArgumentNullException(nameof(recipient), $"The salutation \"{this}\" has no one to greet.");
        }

        return Greeting.Of(this, recipient);
    }
}
