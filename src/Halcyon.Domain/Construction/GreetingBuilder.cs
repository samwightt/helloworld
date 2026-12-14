namespace Halcyon.Domain.Construction;

/// <summary>
/// Builds a <see cref="Greeting"/> step by step (the Builder pattern): say it with a salutation,
/// address it to a recipient, then build. Each step returns a new immutable builder, and building
/// an incomplete greeting fails with a message naming what is missing.
/// </summary>
internal sealed class GreetingBuilder
{
    /// <summary>The choices made so far.</summary>
    private readonly GreetingChoices _choices;

    /// <summary>Creates a builder holding the choices made so far.</summary>
    /// <param name="choices">The choices made so far.</param>
    private GreetingBuilder(GreetingChoices choices) => _choices = choices;

    /// <summary>Starts a builder with nothing chosen yet.</summary>
    /// <returns>An empty builder.</returns>
    public static GreetingBuilder Create() => new(GreetingChoices.None);

    /// <summary>
    /// Starts a builder preset to the default greeting, "Hello" to "World", which callers may then
    /// override. Keeps the default's parts next to the builder that assembles them.
    /// </summary>
    /// <returns>A builder that builds <see cref="Greeting.HelloWorld"/>'s parts unless changed.</returns>
    public static GreetingBuilder Default() => new(GreetingChoices.Standard());

    /// <summary>Chooses the salutation.</summary>
    /// <param name="salutation">The opening word.</param>
    /// <returns>A new builder with the salutation set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="salutation"/> is <see langword="null"/>.</exception>
    public GreetingBuilder Saying(Salutation salutation)
    {
        if (salutation is null)
        {
            throw new ArgumentNullException(nameof(salutation), "A greeting builder cannot say a missing salutation.");
        }

        return new GreetingBuilder(_choices.Saying(salutation));
    }

    /// <summary>Chooses who is greeted.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>A new builder with the recipient set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public GreetingBuilder To(Recipient recipient)
    {
        if (recipient is null)
        {
            throw new ArgumentNullException(nameof(recipient), "A greeting builder cannot address a missing recipient.");
        }

        return new GreetingBuilder(_choices.To(recipient));
    }

    /// <summary>
    /// Names the first part still to be chosen, so "what is missing" is a question the builder can
    /// answer on its own, for the failure message here and for any caller that wants to ask first.
    /// </summary>
    /// <returns>The first <see cref="GreetingPart"/> not yet chosen, salutation before recipient, or <see langword="null"/> if the greeting is complete.</returns>
    public GreetingPart? MissingPart() => _choices.MissingPart();

    /// <summary>Builds the greeting from the choices made.</summary>
    /// <returns>The greeting of the chosen recipient with the chosen salutation.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen.</exception>
    public Greeting Build() => _choices.ToGreeting();
}
