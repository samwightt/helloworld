using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;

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
    /// <summary>The greeting an acceptable receipt must be for.</summary>
    private readonly Greeting _greeting;

    /// <summary>Creates an expectation for one greeting.</summary>
    /// <param name="greeting">The greeting an acceptable receipt must be for.</param>
    private ReceiptExpectation(Greeting greeting) => _greeting = Argument.NotNull(greeting);

    /// <summary>Expects a receipt for the given greeting.</summary>
    /// <param name="greeting">The greeting that was to be delivered.</param>
    /// <returns>An expectation satisfied only by receipts for <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static ReceiptExpectation For(Greeting greeting) => new(greeting);

    /// <summary>Answers whether a receipt satisfies the expectation.</summary>
    /// <param name="receipt">The receipt to judge.</param>
    /// <returns><see langword="true"/> if the receipt is for the expected greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    public bool IsMetBy(DeliveryReceipt receipt) => Argument.NotNull(receipt).IsFor(_greeting);

    /// <summary>
    /// Judges a receipt, or the lack of one, against this expectation. The expectation knows what it
    /// requires, so deciding between the three verdicts is its business, and the verdict only has to
    /// carry the decision.
    /// </summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <returns><see cref="ReceiptVerdict.Missing"/> without a receipt, <see cref="ReceiptVerdict.Mismatched"/> if it is for another greeting, otherwise <see cref="ReceiptVerdict.Accepted"/>.</returns>
    public ReceiptVerdict Judge(DeliveryReceipt? receipt)
    {
        if (receipt is null)
        {
            return ReceiptVerdict.Missing;
        }

        return IsMetBy(receipt) ? ReceiptVerdict.Accepted : ReceiptVerdict.Mismatched;
    }
}
