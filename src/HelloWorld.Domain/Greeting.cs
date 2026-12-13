namespace HelloWorld.Domain;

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
    public static Greeting HelloWorld { get; } = GreetingBuilder.Create().Saying(Salutation.Hello).To(Recipient.World).Build();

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
        ArgumentNullException.ThrowIfNull(salutation);
        ArgumentNullException.ThrowIfNull(recipient);
        Salutation = salutation;
        Recipient = recipient;
    }

    /// <summary>The opening word of the greeting.</summary>
    public Salutation Salutation { get; }

    /// <summary>The person or thing being greeted.</summary>
    public Recipient Recipient { get; }

    /// <summary>Supplies this greeting; a fixed greeting is its own source.</summary>
    /// <returns>This greeting, every time.</returns>
    public Greeting Next() => this;

    /// <summary>
    /// Wraps this greeting in a source that always supplies it, making the "source" role explicit
    /// instead of relying on a greeting happening to be its own source.
    /// </summary>
    /// <returns>A source whose every <see cref="IGreetingSource.Next"/> is this greeting.</returns>
    public IGreetingSource ToSource() => FixedGreetingSource.Of(this);

    /// <summary>
    /// Joins the greeting's parts into one line of text: the salutation, the separator, the
    /// recipient, then the terminator. The greeting owns knowing which parts it has and in what
    /// order they read; callers only choose the punctuation.
    /// </summary>
    /// <param name="separator">Text placed between the salutation and the recipient.</param>
    /// <param name="terminator">Text placed after the recipient.</param>
    /// <returns>The joined text, e.g. <c>Hello, World!</c> for <c>", "</c> and <c>"!"</c>.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public string Join(string separator, string terminator) => Join(new Punctuation(separator, terminator));

    /// <summary>Renders the greeting as finished text using the given punctuation.</summary>
    /// <param name="punctuation">The separator and terminator to use.</param>
    /// <returns>The joined line as <see cref="GreetingText"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The joined line is blank.</exception>
    public GreetingText Render(Punctuation punctuation) => new(Join(punctuation));

    /// <summary>Joins the greeting's parts into one line of text using the given punctuation.</summary>
    /// <param name="punctuation">The separator and terminator to use.</param>
    /// <returns>The salutation, the separator, the recipient, then the terminator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    public string Join(Punctuation punctuation)
    {
        ArgumentNullException.ThrowIfNull(punctuation);
        return punctuation.Apply(Salutation.ToString(), Recipient.ToString());
    }
}
