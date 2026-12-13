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

    /// <summary>
    /// Creates the application that delivers a source's greeting to a writer, named for what it
    /// does so callers outside the Application project say "delivering X to Y" rather than
    /// constructing the class.
    /// </summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <returns>A new application over <paramref name="source"/> and <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingApp Delivering(IGreetingSource source, IGreetingWriter writer) => new(source, writer);
}
