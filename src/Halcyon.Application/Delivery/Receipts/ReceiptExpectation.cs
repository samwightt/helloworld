using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Rules;

namespace Halcyon.Application.Delivery.Receipts;

/// <summary>
/// What a delivery is expected to be proved by (the Specification pattern): a receipt that exists
/// and is for one particular greeting. The question "is this receipt acceptable?" used to be a
/// greeting held by <see cref="ReceiptVerifier"/> plus a comparison written inline; as an object it
/// can be asked directly, named, tested without a verifier, and extended with further criteria
/// without changing the verifier that reports breaches.
/// </summary>
internal sealed class ReceiptExpectation
{
    /// <summary>Whether a receipt exists at all; the first thing any acceptable receipt must satisfy.</summary>
    private static readonly Specification<DeliveryReceipt?> Issued =
        Specification<DeliveryReceipt?>.Where("issued", static receipt => receipt is not null);

    /// <summary>Whether a receipt exists and is for the expected greeting, with the second question asked only of a receipt that exists.</summary>
    private readonly Specification<DeliveryReceipt?> _acceptable;

    /// <summary>The requirements in order, each with the verdict for failing it, so judging is a lookup and not a ladder of conditions.</summary>
    private readonly Rulebook<DeliveryReceipt?, ReceiptVerdict> _rulebook;

    /// <summary>The parts a receipt's greeting must share with the expected one, each named so a mismatch can say which differ.</summary>
    private readonly Specification<Greeting> _sameParts;

    /// <summary>The greeting a receipt must be for.</summary>
    private readonly Greeting _expected;

    /// <summary>Creates an expectation for one greeting.</summary>
    /// <param name="greeting">The greeting an acceptable receipt must be for.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    private ReceiptExpectation(Greeting greeting)
    {
        _expected = Argument.NotNull(greeting);
        var forGreeting = Specification<DeliveryReceipt?>.Where("for the greeting", receipt => receipt!.IsFor(greeting));
        _sameParts = Specification<Greeting>.Where("salutation", received => Equals(greeting.Salutation, received.Salutation))
            .And(Specification<Greeting>.Where("recipient", received => Equals(greeting.Recipient, received.Recipient)));
        _acceptable = Issued.And(forGreeting);
        _rulebook = Rulebook<DeliveryReceipt?, ReceiptVerdict>.Accepting(ReceiptVerdict.Accepted)
            .Requiring(Issued, ReceiptVerdict.Missing)
            .Requiring(forGreeting, ReceiptVerdict.Mismatched);
    }

    /// <summary>Expects a receipt for the given greeting.</summary>
    /// <param name="greeting">The greeting that was to be delivered.</param>
    /// <returns>An expectation satisfied only by receipts for <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static ReceiptExpectation For(Greeting greeting) => new(greeting);

    /// <summary>Answers whether a receipt satisfies the expectation.</summary>
    /// <param name="receipt">The receipt to judge.</param>
    /// <returns><see langword="true"/> if the receipt is for the expected greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    public bool IsMetBy(DeliveryReceipt receipt) => _acceptable.IsSatisfiedBy(Argument.NotNull(receipt));

    /// <summary>
    /// Judges a receipt, or the lack of one, against this expectation. The expectation knows what it
    /// requires, so deciding between the three verdicts is its business, and the verdict only has to
    /// carry the decision.
    /// </summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <returns><see cref="ReceiptVerdict.Missing"/> without a receipt, <see cref="ReceiptVerdict.Mismatched"/> if it is for another greeting, otherwise <see cref="ReceiptVerdict.Accepted"/>.</returns>
    /// <summary>Words what was expected and what was received, for the failure of a verdict that refuses.</summary>
    /// <param name="receipt">The receipt the deliverer issued; may be <see langword="null"/> when it issued none.</param>
    /// <returns>A sentence naming the greeting that was delivered and the one on the receipt, or saying none was issued.</returns>
    public string Describe(DeliveryReceipt? receipt)
    {
        var expected = $"Expected a receipt for \"{Wording(_expected)}\" (checked: {_rulebook.Describe()})";
        if (receipt is null)
        {
            return $"{expected}; none was issued.";
        }

        return $"{expected}; it was for \"{Wording(receipt.Greeting)}\". {Differences(receipt.Greeting)}";
    }

    /// <summary>Says which parts of a received greeting differ from the expected one.</summary>
    /// <param name="received">The greeting on the receipt.</param>
    /// <returns>"Differs in: salutation, recipient." naming each part that differs, or "Differs in: nothing." when every part matches.</returns>
    private string Differences(Greeting received)
    {
        var differing = _sameParts.Unmet(received);
        return $"Differs in: {(differing.Count == 0 ? "nothing" : string.Join(", ", differing))}.";
    }

    /// <summary>Names a greeting by its parts.</summary>
    /// <param name="greeting">The greeting to name.</param>
    /// <returns>The salutation and the recipient, such as "Hello World".</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    private static string Wording(Greeting greeting)
    {
        Argument.NotNull(greeting);
        return $"{greeting.Salutation} {greeting.Recipient}";
    }

    public ReceiptVerdict Judge(DeliveryReceipt? receipt) => _rulebook.Judge(receipt);
}
