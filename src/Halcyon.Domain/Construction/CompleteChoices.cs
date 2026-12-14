namespace Halcyon.Domain.Construction;

/// <summary>
/// Choices that are known to be complete (the type-state pattern): a salutation and a recipient,
/// both present. <see cref="GreetingChoices"/> may lack either, so every consumer had to ask
/// whether it was complete and then fetch the parts under that assumption; once completeness has
/// been checked, this type carries the proof in its shape, so building the greeting from it has
/// nothing left to check.
/// </summary>
internal sealed class CompleteChoices
{
    /// <summary>The chosen salutation.</summary>
    private readonly Salutation _salutation;

    /// <summary>The chosen recipient.</summary>
    private readonly Recipient _recipient;

    /// <summary>Creates complete choices from the two parts.</summary>
    /// <param name="salutation">The chosen salutation.</param>
    /// <param name="recipient">The chosen recipient.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    private CompleteChoices(Salutation salutation, Recipient recipient)
    {
        _salutation = Argument.NotNull(salutation, typeof(CompleteChoices));
        _recipient = Argument.NotNull(recipient, typeof(CompleteChoices));
    }

    /// <summary>Makes complete choices from two parts that are both present.</summary>
    /// <param name="salutation">The chosen salutation.</param>
    /// <param name="recipient">The chosen recipient.</param>
    /// <returns>Choices holding both parts.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static CompleteChoices Of(Salutation salutation, Recipient recipient) => new(salutation, recipient);

    /// <summary>Builds the greeting these choices describe.</summary>
    /// <returns>A greeting of the chosen salutation and recipient.</returns>
    public Greeting ToGreeting() => _recipient.GreetedBy(_salutation);
}
