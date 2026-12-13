using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Creates the greeting writers a terminal hands out (the Abstract Factory pattern), the writer-side
/// counterpart of <see cref="ILineSinkFactory"/>: how a sink and a layout become a writer is a
/// replaceable choice instead of a static call that <see cref="Terminal"/> makes.
/// </summary>
internal interface IGreetingWriterFactory
{
    /// <summary>Creates a writer that lays greetings out and writes them to a sink.</summary>
    /// <param name="output">The sink each greeting line is written to.</param>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>A writer that renders greetings with <paramref name="formatter"/> and writes them to <paramref name="output"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter);
}
