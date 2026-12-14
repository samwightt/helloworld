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
    /// <summary>
    /// The receipts already accepted, each with the greeting it was accepted for. A delivery is
    /// verified at more than one point (the deliverer stack and the pipeline that drew the
    /// greeting); the second look at the same receipt for the same greeting is answered from here.
    /// Weakly held, so remembering a receipt never keeps it alive.
    /// </summary>
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DeliveryReceipt, Greeting> Accepted = new();

    /// <summary>What an acceptable receipt must satisfy.</summary>
    private readonly ReceiptExpectation _expected;

    /// <summary>The greeting a receipt must be for.</summary>
    private readonly Greeting _greeting;

    /// <summary>Creates a verifier for one expected greeting.</summary>
    /// <param name="expected">The greeting a receipt must be for.</param>
    private ReceiptVerifier(Greeting expected)
    {
        _greeting = expected ?? throw new ArgumentNullException(nameof(expected), "A receipt verifier needs the greeting whose receipt it is to verify.");
        _expected = ReceiptExpectation.For(expected);
    }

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
        return IsAlreadyAccepted(receipt) ? receipt! : Remember(Judge(receipt).Enforce(receipt, _expected));
    }

    /// <summary>Says whether this very receipt was already accepted for the expected greeting.</summary>
    /// <param name="receipt">The receipt, if any.</param>
    /// <returns><see langword="true"/> only for a receipt that an earlier verification accepted for an equal greeting.</returns>
    public bool IsAlreadyAccepted(DeliveryReceipt? receipt) =>
        receipt is not null && Accepted.TryGetValue(receipt, out var greeting) && _greeting.Equals(greeting);

    /// <summary>Records that a receipt was accepted for the expected greeting.</summary>
    /// <param name="accepted">The receipt that passed verification.</param>
    /// <returns><paramref name="accepted"/>, so verification can end with it.</returns>
    private DeliveryReceipt Remember(DeliveryReceipt accepted)
    {
        Accepted.AddOrUpdate(accepted, _greeting);
        return accepted;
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
        if (issued is null)
        {
            throw new ArgumentNullException(nameof(issued), $"No receipt was issued for {_greeting.Describe()}.");
        }

        return Verify(issued);
    }
}
