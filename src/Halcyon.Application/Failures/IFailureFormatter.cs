using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;

namespace Halcyon.Application.Failures;

/// <summary>Renders a failure (the exception that stopped the application) as a line of text, so how a failure reads can vary independently of where it is written.</summary>
public interface IFailureFormatter : ITextFormatter<Exception>
{
}
