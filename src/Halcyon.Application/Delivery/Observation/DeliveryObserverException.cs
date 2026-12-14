using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Application.Delivery.Observation;

/// <summary>
/// A delivery observer failed while it was being told about a delivery. Names the observer at the bottom of
/// its layers and the greeting of the receipt it was given, so a failure met in the middle of a run says which
/// listener broke and on which delivery, not only what went wrong inside it.
/// </summary>
internal sealed class DeliveryObserverException : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="observer">The observer that was being told, before any layers.</param>
    /// <param name="receipt">The receipt it was told about.</param>
    /// <param name="cause">What the observer threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliveryObserverException(object observer, DeliveryReceipt receipt, Exception cause)
        : base($"The observer {TypeNames.Of(Argument.NotNull(observer))} failed when told about the delivery of {Argument.NotNull(receipt).Greeting.Describe()}", Argument.NotNull(cause))
    {
        ObserverName = TypeNames.Of(observer);
    }

    /// <summary>The readable type name of the observer that failed.</summary>
    public string ObserverName { get; }

    /// <summary>Decides whether a failure from an observer is worth naming the observer for.</summary>
    /// <param name="failure">What the observer threw.</param>
    /// <returns><see langword="false"/> for a failure already named, a fatal failure or a cancellation; otherwise <see langword="true"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses(Exception failure) =>
        Argument.NotNull(failure) is not DeliveryObserverException
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure);
}
