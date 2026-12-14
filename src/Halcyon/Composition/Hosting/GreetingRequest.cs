using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// Everything the user chose about the one greeting to print: what it says and how it is laid out.
/// One value to hand from the command line to the host, so each new option extends this record
/// instead of adding another parameter to every method on the way.
/// </summary>
/// <param name="Greeting">What the greeting says.</param>
/// <param name="Layout">How the greeting is written as a line.</param>
internal sealed record GreetingRequest(Greeting Greeting, GreetingLayout Layout)
{
    /// <summary>What the application prints when nothing is asked for: "Hello, World!".</summary>
    public static GreetingRequest Default { get; } = new(Greeting.HelloWorld, GreetingLayout.Classic);
}
