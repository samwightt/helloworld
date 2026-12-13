using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers.Assembly;

namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// The production <see cref="IGreetingWriterFactory"/>: assembles the standard writer stack (a text
/// writer that lays greetings out, behind a composite, a re-entry guard and a synchronising
/// decorator) through <see cref="GreetingWriterBuilder"/>. It replaces the static helper that did
/// this, so the one place that knows how writers are put together is an object a terminal is
/// given, as sinks have long been, rather than a type it calls.
/// </summary>
internal sealed class StandardGreetingWriterFactory : IGreetingWriterFactory
{
    /// <summary>The one instance; the factory holds no state.</summary>
    public static StandardGreetingWriterFactory Instance { get; } = new();

    /// <summary>Creates the factory; use <see cref="Instance"/>.</summary>
    private StandardGreetingWriterFactory()
    {
    }

    /// <inheritdoc />
    public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) =>
        GreetingWriterBuilder.For(output, formatter);
}
