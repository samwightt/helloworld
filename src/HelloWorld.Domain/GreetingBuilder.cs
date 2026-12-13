namespace HelloWorld.Domain;

/// <summary>
/// Builds a <see cref="Greeting"/> step by step (the Builder pattern): say it with a salutation,
/// address it to a recipient, then build. Each step returns a new immutable builder, and building
/// an incomplete greeting fails with a message naming what is missing.
/// </summary>
internal sealed class GreetingBuilder
{
    /// <summary>The salutation chosen so far, or <see langword="null"/> if none.</summary>
    private readonly Salutation? _salutation;

    /// <summary>The recipient chosen so far, or <see langword="null"/> if none.</summary>
    private readonly Recipient? _recipient;

    /// <summary>Creates a builder holding the choices made so far.</summary>
    /// <param name="salutation">The salutation chosen so far, if any.</param>
    /// <param name="recipient">The recipient chosen so far, if any.</param>
    private GreetingBuilder(Salutation? salutation, Recipient? recipient)
    {
        _salutation = salutation;
        _recipient = recipient;
    }

    /// <summary>Starts a builder with nothing chosen yet.</summary>
    /// <returns>An empty builder.</returns>
    public static GreetingBuilder Create() => new(null, null);

    /// <summary>
    /// Starts a builder preset to the default greeting, "Hello" to "World", which callers may then
    /// override. Keeps the default's parts next to the builder that assembles them.
    /// </summary>
    /// <returns>A builder that builds <see cref="Greeting.HelloWorld"/>'s parts unless changed.</returns>
    public static GreetingBuilder Default() => Create().Saying(Salutation.Hello).To(Recipient.World);

    /// <summary>Chooses the salutation.</summary>
    /// <param name="salutation">The opening word.</param>
    /// <returns>A new builder with the salutation set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="salutation"/> is <see langword="null"/>.</exception>
    public GreetingBuilder Saying(Salutation salutation)
    {
        ArgumentNullException.ThrowIfNull(salutation);
        return new GreetingBuilder(salutation, _recipient);
    }

    /// <summary>Chooses who is greeted.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>A new builder with the recipient set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public GreetingBuilder To(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new GreetingBuilder(_salutation, recipient);
    }

    /// <summary>Builds the greeting from the choices made.</summary>
    /// <returns>The greeting of the chosen recipient with the chosen salutation.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen.</exception>
    public Greeting Build()
    {
        if (_salutation is null)
        {
            throw new InvalidOperationException("A greeting needs a salutation.");
        }

        if (_recipient is null)
        {
            throw new InvalidOperationException("A greeting needs a recipient.");
        }

        return _recipient.GreetedBy(_salutation);
    }
}
