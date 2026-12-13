using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Renders a <see cref="Greeting"/> as display text.</summary>
public interface IGreetingFormatter
{
    /// <summary>Renders the greeting as text.</summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The text representation of <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    string Format(Greeting greeting);
}
