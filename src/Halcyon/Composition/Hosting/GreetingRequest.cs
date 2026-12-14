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
/// <param name="Times">How many times the greeting is printed, from 1 to <see cref="MostTimes"/>.</param>
internal sealed record GreetingRequest(Greeting Greeting, GreetingLayout Layout, int Times = 1)
{
    /// <summary>The most times one greeting may be repeated, so a typo cannot flood the terminal.</summary>
    public const int MostTimes = 100;

    /// <summary>What the application prints when nothing is asked for: "Hello, World!" once.</summary>
    public static GreetingRequest Default { get; } = new(Greeting.HelloWorld, GreetingLayout.Classic);
}
