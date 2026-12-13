using Halcyon.Domain;

namespace Halcyon.Output.Writers;

/// <summary>Delivers a greeting somewhere (console, file, ...).</summary>
public interface IGreetingWriter
{
    /// <summary>Delivers the given greeting to this writer's destination.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    void Write(Greeting greeting);
}
