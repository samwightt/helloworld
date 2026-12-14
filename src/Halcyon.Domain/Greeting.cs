using Halcyon.Domain.Construction;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Sources;

namespace Halcyon.Domain;

/// <summary>
/// An immutable greeting: a <see cref="Salutation"/> addressed to a <see cref="Recipient"/>.
/// It is pure domain data: how it is rendered as text is the job of an
/// output-layer greeting formatter, so presentation can vary independently.
/// As an <see cref="IGreetingSource"/> it is the simplest source there is: one that
/// always supplies itself, so no separate "fixed greeting" source class is needed.
/// </summary>
public sealed record Greeting : IGreetingSource
{
    /// <summary>The default greeting, "Hello" addressed to "World", owned by the domain rather than assembled by callers.</summary>
    public static Greeting HelloWorld { get; } = GreetingBuilder.Default().Build();

    /// <summary>Pairs a salutation with the recipient it greets, reading as "salutation of recipient".</summary>
    /// <param name="salutation">The opening word.</param>
    /// <param name="recipient">Who is being greeted.</param>
    /// <returns>The greeting of <paramref name="recipient"/> with <paramref name="salutation"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="salutation"/> or <paramref name="recipient"/> is <see langword="null"/>.
    /// </exception>
    public static Greeting Of(Salutation salutation, Recipient recipient) => new(salutation, recipient);

    /// <summary>Creates a greeting from its two parts.</summary>
    /// <param name="salutation">The opening word.</param>
    /// <param name="recipient">Who is being greeted.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="salutation"/> or <paramref name="recipient"/> is <see langword="null"/>.
    /// </exception>
    public Greeting(Salutation salutation, Recipient recipient)
    {
        Salutation = Argument.NotNull(salutation, typeof(Greeting));
        Recipient = Argument.NotNull(recipient, typeof(Greeting));
    }

    /// <summary>The opening word of the greeting.</summary>
    public Salutation Salutation { get; }

    /// <summary>The person or thing being greeted.</summary>
    public Recipient Recipient { get; }

    /// <summary>
    /// The two pieces this greeting is made of, as a line's parts: the salutation, then the
    /// recipient. The greeting is what knows its own parts and their order, so framing a greeting
    /// no longer reaches into it for each part.
    /// </summary>
    /// <returns>The salutation and recipient as <see cref="LineParts"/>.</returns>
    internal LineParts ToLineParts() => LineParts.Of(Salutation, Recipient);

    /// <summary>
    /// Answers whether another greeting says the same thing: the same salutation to the same
    /// recipient. What "the same greeting" means is the greeting's own business, so callers that
    /// check a greeting against another (a receipt against what was delivered, say) ask it instead
    /// of comparing it from outside.
    /// </summary>
    /// <param name="other">The greeting to compare with.</param>
    /// <returns><see langword="true"/> if <paramref name="other"/> has an equal salutation and recipient.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
    public bool IsSameAs(Greeting other)
    {
        if (other is null)
        {
            throw new ArgumentNullException(nameof(other), $"There is no greeting to compare {Describe()} with.");
        }

        return Equals(other);
    }

    /// <summary>The longest a greeting's wording may be in a message, in visible characters.</summary>
    public const int LongestWording = 80;

    /// <summary>Names the greeting by what it says, for messages.</summary>
    /// <returns>The salutation and recipient in quotes on one line ("Hello World"), cut short with an ellipsis inside the quotes when longer than <see cref="LongestWording"/>.</returns>
    public string Describe() => $"\"{Text.Lines.LineText.Squeeze($"{Salutation} {Recipient}", LongestWording)}\"";

    /// <summary>Supplies this greeting; a fixed greeting is its own source.</summary>
    /// <returns>This greeting, every time.</returns>
    public Greeting Next() => this;

    /// <summary>
    /// Wraps this greeting in a source that always supplies it, making the "source" role explicit
    /// instead of relying on a greeting happening to be its own source.
    /// </summary>
    /// <returns>A source whose every <see cref="IGreetingSource.Next"/> is this greeting.</returns>
    public IGreetingSource ToSource() => FixedGreetingSource.Of(this);

    /// <summary>Renders the greeting as finished text using the given punctuation.</summary>
    /// <param name="punctuation">The separator and terminator to use.</param>
    /// <returns>The joined line as <see cref="GreetingText"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The joined line is blank.</exception>
    public GreetingText Render(Punctuation punctuation)
    {
        if (punctuation is null)
        {
            throw new ArgumentNullException(nameof(punctuation), $"{Describe()} cannot be rendered without punctuation.");
        }

        return punctuation.ToRenderer().Render(this);
    }
}
