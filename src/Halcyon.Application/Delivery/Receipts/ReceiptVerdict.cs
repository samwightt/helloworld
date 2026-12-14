using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Application.Delivery.Receipts;

/// <summary>
/// The judgement passed on a receipt: accepted, missing, or for the wrong greeting (a type-safe
/// enumeration whose members are subclasses, so each verdict carries its own behaviour: the State
/// pattern's outcome). <see cref="ReceiptVerifier"/> used to decide and
/// enforce in one step, with the two breaches held as its own fields. Making the judgement a value
/// separates deciding from enforcing, lets each verdict carry its own wording, and lets callers
/// ask what was decided without catching an exception.
/// </summary>
internal abstract class ReceiptVerdict
{
    /// <summary>The receipt exists and is for the expected greeting.</summary>
    public static ReceiptVerdict Accepted { get; } = new AcceptingVerdict();

    /// <summary>No receipt was issued.</summary>
    public static ReceiptVerdict Missing { get; } = new RefusingVerdict(Breach.Of("The deliverer issued no receipt."));

    /// <summary>A receipt was issued, but for a different greeting.</summary>
    public static ReceiptVerdict Mismatched { get; } =
        new RefusingVerdict(Breach.Of("The deliverer issued a receipt for a different greeting than it delivered."));

    /// <summary>Creates a verdict; private so the only verdicts are the nested ones.</summary>
    private ReceiptVerdict()
    {
    }

    /// <summary>Whether this verdict lets the receipt through.</summary>
    public abstract bool IsAccepted { get; }

    /// <summary>Judges a receipt against what was expected of it.</summary>
    /// <param name="receipt">The receipt that was issued, if any.</param>
    /// <param name="expectation">What an acceptable receipt must satisfy.</param>
    /// <returns><see cref="Missing"/> without a receipt, <see cref="Mismatched"/> if it fails the expectation, otherwise <see cref="Accepted"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expectation"/> is <see langword="null"/>.</exception>
    public static ReceiptVerdict On(DeliveryReceipt? receipt, ReceiptExpectation expectation)
    {
        if (expectation is null)
        {
            throw new ArgumentNullException(nameof(expectation), "A verdict cannot be reached without an expectation to judge the receipt against.");
        }

        return expectation.Judge(receipt);
    }

    /// <summary>Lets the receipt through if this verdict accepts it, and refuses it with the verdict's breach otherwise.</summary>
    /// <param name="receipt">The receipt that was judged.</param>
    /// <param name="expectation">What the receipt was judged against; a refusal quotes it, so the failure says what was expected and what arrived.</param>
    /// <returns><paramref name="receipt"/>, when this verdict is <see cref="Accepted"/>.</returns>
    /// <exception cref="InvalidOperationException">The verdict is a refusal.</exception>
    public abstract DeliveryReceipt Enforce(DeliveryReceipt? receipt, ReceiptExpectation expectation);

    /// <summary>The wording of the refusal, or an empty string for the accepting verdict.</summary>
    /// <returns>The breach message, if any.</returns>
    public abstract override string ToString();

    /// <summary>The verdict that lets a receipt through.</summary>
    private sealed class AcceptingVerdict : ReceiptVerdict
    {
        /// <inheritdoc />
        public override bool IsAccepted => true;

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>: an accepted receipt always exists.</exception>
        public override DeliveryReceipt Enforce(DeliveryReceipt? receipt, ReceiptExpectation expectation)
        {
            if (receipt is null)
            {
                throw new ArgumentNullException(nameof(receipt), "An accepting verdict was asked to hand back a receipt that is missing.");
            }

            return receipt;
        }

        /// <inheritdoc />
        public override string ToString() => string.Empty;
    }

    /// <summary>A verdict that refuses a receipt with the breach it stands for.</summary>
    private sealed class RefusingVerdict : ReceiptVerdict
    {
        /// <summary>What refusing throws.</summary>
        private readonly Breach _breach;

        /// <summary>Creates a refusing verdict.</summary>
        /// <param name="breach">The breach this verdict stands for.</param>
        /// <exception cref="ArgumentNullException"><paramref name="breach"/> is <see langword="null"/>.</exception>
        public RefusingVerdict(Breach breach)
        {
            _breach = Argument.NotNull(breach);
        }

        /// <inheritdoc />
        public override bool IsAccepted => false;

        /// <inheritdoc />
        public override DeliveryReceipt Enforce(DeliveryReceipt? receipt, ReceiptExpectation expectation)
        {
            var refusal = Breach.Of($"{_breach.Message} {Argument.NotNull(expectation).Describe(receipt)}").ToException();
            throw refusal;
        }

        /// <inheritdoc />
        public override string ToString() => _breach.Message;
    }
}
