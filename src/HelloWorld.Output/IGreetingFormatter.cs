using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Renders a <see cref="Greeting"/> as display text.</summary>
public interface IGreetingFormatter : ITextFormatter<Greeting>
{
}
