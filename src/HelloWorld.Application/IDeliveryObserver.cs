namespace HelloWorld.Application;

/// <summary>Told about each delivery after it has happened (the Observer pattern), so logging, metrics or auditing can listen without the deliverer knowing about them.</summary>
internal interface IDeliveryObserver
{
    /// <summary>Called after a greeting has been written.</summary>
    /// <param name="receipt">The receipt for the delivered greeting.</param>
    void Delivered(DeliveryReceipt receipt);
}
