namespace HelloWorld.Domain;

/// <summary>
/// Builds a <see cref="Greeting"/> step by step (the Builder pattern): say it with a salutation,
/// address it to a recipient, then build. Each step returns a new immutable builder, and building
/// an incomplete greeting fails with a message naming what is missing.
/// </summary>
internal sealed class GreetingBuilder
{
    /// <summary>The salutation chosen so far, if any.</summary>
    private readonly Chosen<Salutation> _salutation;

    /// <summary>The recipient chosen so far, if any.</summary>
    private readonly Chosen<Recipient> _recipient;

    /// <summary>Creates a builder holding the choices made so far.</summary>
    /// <param name="salutation">The salutation chosen so far, if any.</param>
    /// <param name="recipient">The recipient chosen so far, if any.</param>
    private GreetingBuilder(Chosen<Salutation> salutation, Chosen<Recipient> recipient)
    {
        _salutation = salutation;
        _recipient = recipient;
    }

    /// <summary>Starts a builder with nothing chosen yet.</summary>
    /// <returns>An empty builder.</returns>
    public static GreetingBuilder Create() => new(Chosen<Salutation>.Nothing, Chosen<Recipient>.Nothing);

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
        return new GreetingBuilder(Chosen<Salutation>.Of(salutation), _recipient);
    }

    /// <summary>Chooses who is greeted.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>A new builder with the recipient set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public GreetingBuilder To(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new GreetingBuilder(_salutation, Chosen<Recipient>.Of(recipient));
    }

    /// <summary>
    /// Names the first part still to be chosen, so "what is missing" is a question the builder can
    /// answer on its own, for the failure message here and for any caller that wants to ask first.
    /// </summary>
    /// <returns>The first <see cref="GreetingPart"/> not yet chosen, salutation before recipient, or <see langword="null"/> if the greeting is complete.</returns>
    public GreetingPart? MissingPart() =>
        _salutation.Lacking(GreetingPart.Salutation) ?? _recipient.Lacking(GreetingPart.Recipient);

    /// <summary>Builds the greeting from the choices made.</summary>
    /// <returns>The greeting of the chosen recipient with the chosen salutation.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen.</exception>
    public Greeting Build()
    {
        var missing = MissingPart();
        if (missing is not null)
        {
            throw new InvalidOperationException(missing.Requirement());
        }

        return _recipient.Value.GreetedBy(_salutation.Value);
    }
}
