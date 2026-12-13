using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Assembles the greeting writers the Output project hands out, in one place: a text writer that
/// lays greetings out and writes them as lines, behind a composite so callers hold one writer
/// however many destinations are added later. Keeps <see cref="Terminal"/> from knowing how
/// writers are put together.
/// </summary>
internal static class GreetingWriters
{
    /// <summary>Assembles the standard writer for a sink and a layout.</summary>
    /// <param name="output">The sink each greeting line is written to.</param>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>A writer that renders greetings with <paramref name="formatter"/> and writes them to <paramref name="output"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IGreetingWriter For(ILineSink output, IGreetingFormatter formatter) =>
        SynchronizedGreetingWriter.Over(
            NonReentrantGreetingWriter.Over(CompositeGreetingWriter.Of().Then(TextGreetingWriter.To(output, formatter))));
}
