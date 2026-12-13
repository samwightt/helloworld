using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>Renders a <see cref="Greeting"/> as display text.</summary>
public interface IGreetingFormatter : ITextFormatter<Greeting>
{
}
