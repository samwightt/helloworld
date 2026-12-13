using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Delivers whatever greeting its source supplies using its writer, then reports success.</summary>
internal sealed class GreetingApp : CommandApplication<DeliveryReceipt>
{
    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer)
        : base(new DeliverGreetingCommand(source, writer), new DeliveryExitCodePolicy())
    {
    }
}
