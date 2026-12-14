using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;

namespace Halcyon.Application.Delivery.Receipts;

/// <summary>
/// The rule for when a receipt can be accepted as proof of a delivery: it must exist and it must
/// be for the greeting that was asked to be delivered. The rule used to live inside the decorator
/// that applies it; as an object of its own it can be created for one expected greeting, tested
/// without a deliverer, and reused by anything else that needs to vet a receipt.
/// </summary>
internal sealed class ReceiptVerifier
{
    /// <summary>What an acceptable receipt must satisfy.</summary>
    private readonly ReceiptExpectation _expected;

    /// <summary>Creates a verifier for one expected greeting.</summary>
    /// <param name="expected">The greeting a receipt must be for.</param>
    private ReceiptVerifier(Greeting expected) => _expected = ReceiptExpectation.For(expected);

    /// <summary>Creates a verifier that accepts only receipts for the given greeting.</summary>
    /// <param name="greeting">The greeting that was to be delivered.</param>
    /// <returns>A verifier expecting <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static ReceiptVerifier Expecting(Greeting greeting) => new(greeting);

    /// <summary>
    /// Passes judgement on a receipt without enforcing it: the deciding half of
    /// <see cref="Verify"/>, public so that a verdict can be inspected, logged or enforced later
    /// by whoever holds it.
    /// </summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <returns>The verdict on <paramref name="receipt"/> against the expected greeting.</returns>
    public ReceiptVerdict Judge(DeliveryReceipt? receipt)
    {
        return ReceiptVerdict.On(receipt, _expected);
    }

    /// <summary>Accepts a receipt, or refuses it with a named breach.</summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <returns><paramref name="receipt"/>, now known to exist and to be for the expected greeting.</returns>
    /// <exception cref="InvalidOperationException">There is no receipt, or it is for a different greeting.</exception>
    public DeliveryReceipt Verify(DeliveryReceipt? receipt)
    {
        return Judge(receipt).Enforce(receipt, _expected);
    }

    /// <summary>
    /// Accepts a receipt already known to exist, or refuses it if it is for another greeting. This
    /// is the matching half of <see cref="Verify"/>, separate so the two rules (a receipt must exist;
    /// it must be for the expected greeting) can each be applied and tested alone.
    /// </summary>
    /// <param name="issued">The receipt that was issued.</param>
    /// <returns><paramref name="issued"/>, now known to be for the expected greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="issued"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The receipt is for a different greeting.</exception>
    public DeliveryReceipt VerifyIssued(DeliveryReceipt issued)
    {
        return Judge(Argument.NotNull(issued)).Enforce(issued, _expected);
    }
}
