using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Patterns;

namespace Halcyon.Application.Delivery.Receipts;

/// <summary>
/// The judgement passed on a receipt: accepted, missing, or for the wrong greeting (a type-safe
/// enumeration, the State pattern's outcome). <see cref="ReceiptVerifier"/> used to decide and
/// enforce in one step, with the two breaches held as its own fields. Making the judgement a value
/// separates deciding from enforcing, lets each verdict carry its own wording, and lets callers
/// ask what was decided without catching an exception.
/// </summary>
internal sealed class ReceiptVerdict
{
    /// <summary>The receipt exists and is for the expected greeting.</summary>
    public static ReceiptVerdict Accepted { get; } = new(null);

    /// <summary>No receipt was issued.</summary>
    public static ReceiptVerdict Missing { get; } = new(Breach.Of("The deliverer issued no receipt."));

    /// <summary>A receipt was issued, but for a different greeting.</summary>
    public static ReceiptVerdict Mismatched { get; } =
        new(Breach.Of("The deliverer issued a receipt for a different greeting than it delivered."));

    /// <summary>What refusing this verdict throws; <see langword="null"/> for the accepting verdict.</summary>
    private readonly Breach? _breach;

    /// <summary>Creates a verdict.</summary>
    /// <param name="breach">The breach this verdict stands for, or <see langword="null"/> if it accepts.</param>
    private ReceiptVerdict(Breach? breach) => _breach = breach;

    /// <summary>Whether this verdict lets the receipt through.</summary>
    public bool IsAccepted => _breach is null;

    /// <summary>Judges a receipt against what was expected of it.</summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <param name="expectation">What an acceptable receipt must satisfy.</param>
    /// <returns><see cref="Missing"/> without a receipt, <see cref="Mismatched"/> if it fails the expectation, otherwise <see cref="Accepted"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expectation"/> is <see langword="null"/>.</exception>
    public static ReceiptVerdict On(DeliveryReceipt? receipt, ReceiptExpectation expectation)
    {
        Argument.NotNull(expectation);
        if (receipt is null)
        {
            return Missing;
        }

        return expectation.IsMetBy(receipt) ? Accepted : Mismatched;
    }

    /// <summary>Lets the receipt through if this verdict accepts it, and refuses it with the verdict's breach otherwise.</summary>
    /// <param name="receipt">The receipt that was judged.</param>
    /// <returns><paramref name="receipt"/>, when this verdict is <see cref="Accepted"/>.</returns>
    /// <exception cref="InvalidOperationException">The verdict is a refusal.</exception>
    public DeliveryReceipt Enforce(DeliveryReceipt? receipt)
    {
        _breach?.UnlessHolds(false);
        return receipt!;
    }

    /// <summary>The wording of the refusal, or an empty string for the accepting verdict.</summary>
    /// <returns>The breach message, if any.</returns>
    public override string ToString() => _breach?.Message ?? string.Empty;
}
