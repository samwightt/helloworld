namespace Halcyon.Domain.Construction;

/// <summary>
/// The choices made so far toward a greeting (a salutation and a recipient, either possibly still
/// unchosen), as an immutable value of its own. The builder used to hold the two choices as
/// separate fields and also decide when they added up to a greeting; separating the state from the
/// fluent steps that fill it means "what has been chosen, what is missing, and does it make a
/// greeting" is answered here, and the builder is only the vocabulary for filling it in.
/// </summary>
internal sealed class GreetingChoices
{
    /// <summary>The salutation chosen so far, if any.</summary>
    private readonly Chosen<Salutation> _salutation;

    /// <summary>The recipient chosen so far, if any.</summary>
    private readonly Chosen<Recipient> _recipient;

    /// <summary>Creates choices from the two parts.</summary>
    /// <param name="salutation">The salutation chosen so far, if any.</param>
    /// <param name="recipient">The recipient chosen so far, if any.</param>
    private GreetingChoices(Chosen<Salutation> salutation, Chosen<Recipient> recipient)
    {
        _salutation = salutation;
        _recipient = recipient;
    }

    /// <summary>
    /// The choices that make the default greeting, "Hello" to "World". Declared on the choices they
    /// describe, as the standard framing is on <see cref="Framing"/>, so the default is defined
    /// where the pair of choices is and the builder just asks for it.
    /// </summary>
    /// <returns>Choices with <see cref="Salutation.Hello"/> and <see cref="Recipient.World"/> chosen.</returns>
    public static GreetingChoices Standard() => Of(Salutation.Hello, Recipient.World);

    /// <summary>Choices with nothing chosen yet.</summary>
    public static GreetingChoices None { get; } = new(Chosen<Salutation>.Nothing, Chosen<Recipient>.Nothing);

    /// <summary>
    /// Makes choices with both parts already chosen, the complete state that the defaults and any
    /// caller holding both parts want, without replaying the two steps one by one.
    /// </summary>
    /// <param name="salutation">The opening word.</param>
    /// <param name="recipient">Who is greeted.</param>
    /// <returns>Choices with both parts chosen, which <see cref="MissingPart"/> reports as complete.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingChoices Of(Salutation salutation, Recipient recipient) =>
        new(Chosen<Salutation>.Of(salutation), Chosen<Recipient>.Of(recipient));

    /// <summary>Records the salutation.</summary>
    /// <param name="salutation">The opening word.</param>
    /// <returns>New choices with the salutation set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="salutation"/> is <see langword="null"/>.</exception>
    public GreetingChoices Saying(Salutation salutation) => new(Chosen<Salutation>.Of(salutation), _recipient);

    /// <summary>Records who is greeted.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>New choices with the recipient set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public GreetingChoices To(Recipient recipient) => new(_salutation, Chosen<Recipient>.Of(recipient));

    /// <summary>Names the first part still to be chosen.</summary>
    /// <returns>The first <see cref="GreetingPart"/> not yet chosen, salutation before recipient, or <see langword="null"/> if both are chosen.</returns>
    public GreetingPart? MissingPart() => MissingParts().FirstOrDefault();

    /// <summary>Names every part still to be chosen, so a failure can report all of them at once.</summary>
    /// <returns>The parts not yet chosen, salutation before recipient; empty if both are chosen.</returns>
    public IReadOnlyList<GreetingPart> MissingParts()
    {
        var missing = new List<GreetingPart>(2);
        foreach (var part in new[] { _salutation.Lacking(GreetingPart.Salutation), _recipient.Lacking(GreetingPart.Recipient) })
        {
            if (part is not null)
            {
                missing.Add(part);
            }
        }

        return missing;
    }

    /// <summary>
    /// Answers whether both parts have been chosen, so callers ask the question directly instead of
    /// inferring it from "is there a missing part" and so <see cref="RequireComplete"/> can be
    /// read as "if complete, carry on; otherwise name what is missing".
    /// </summary>
    /// <returns><see langword="true"/> if the salutation and the recipient have both been chosen.</returns>
    public bool IsComplete() => MissingParts().Count == 0;

    /// <summary>
    /// Insists that both parts have been chosen, as a step of its own, so "are these choices fit
    /// to make a greeting" is a check callers can make before building and not only a failure
    /// buried inside <see cref="ToGreeting"/>.
    /// </summary>
    /// <returns>These same choices, now known to be complete.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen; the message names every part missing.</exception>
    public GreetingChoices RequireComplete()
    {
        var missing = MissingParts();
        return missing.Count == 0
            ? this
            : throw new InvalidOperationException(GreetingPart.RequirementOf(missing));
    }

    /// <summary>Reads the chosen salutation, so building a greeting asks the choices instead of reaching into another instance's fields.</summary>
    /// <returns>The salutation that was chosen.</returns>
    /// <exception cref="InvalidOperationException">No salutation has been chosen.</exception>
    public Salutation ChosenSalutation() => _salutation.Require(GreetingPart.Salutation);

    /// <summary>Reads the chosen recipient, so building a greeting asks the choices instead of reaching into another instance's fields.</summary>
    /// <returns>The recipient that was chosen.</returns>
    /// <exception cref="InvalidOperationException">No recipient has been chosen.</exception>
    public Recipient ChosenRecipient() => _recipient.Require(GreetingPart.Recipient);

    /// <summary>Makes the greeting the choices describe.</summary>
    /// <returns>The greeting of the chosen recipient with the chosen salutation.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen.</exception>
    public Greeting ToGreeting() => ToComplete().ToGreeting();

    /// <summary>
    /// Checks the choices are complete and returns them as <see cref="CompleteChoices"/>, whose type
    /// says both parts are present.
    /// </summary>
    /// <returns>Complete choices holding the chosen salutation and recipient.</returns>
    /// <exception cref="InvalidOperationException">The salutation or the recipient has not been chosen.</exception>
    public CompleteChoices ToComplete()
    {
        var complete = RequireComplete();
        return CompleteChoices.Of(complete.ChosenSalutation(), complete.ChosenRecipient());
    }
}
