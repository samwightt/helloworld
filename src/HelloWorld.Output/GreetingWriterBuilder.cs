using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Builds the standard greeting writer step by step (the Builder pattern): say where lines go,
/// say how greetings are laid out, then build. Each step returns a new immutable builder, and
/// building before both are chosen fails with a message naming what is missing. The writer it
/// builds is the program's full stack, and this class is the one place that knows its layers and
/// their order: a text writer, inside a composite (so more destinations can be added), inside a
/// re-entrancy guard, inside a synchronising decorator.
/// </summary>
internal sealed class GreetingWriterBuilder
{
    /// <summary>The choices made so far.</summary>
    private readonly WriterChoices _choices;

    /// <summary>Creates a builder holding the choices made so far.</summary>
    /// <param name="choices">The choices made so far.</param>
    private GreetingWriterBuilder(WriterChoices choices) => _choices = choices;

    /// <summary>Starts a builder with nothing chosen yet.</summary>
    /// <returns>An empty builder.</returns>
    public static GreetingWriterBuilder Create() => new(WriterChoices.None);

    /// <summary>Chooses where greeting lines are written.</summary>
    /// <param name="output">The sink each line goes to.</param>
    /// <returns>A new builder with the sink set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public GreetingWriterBuilder WritingTo(ILineSink output) => new(_choices.WritingTo(output));

    /// <summary>Chooses how greetings are laid out.</summary>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>A new builder with the layout set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public GreetingWriterBuilder LaidOutBy(IGreetingFormatter formatter) => new(_choices.LaidOutBy(formatter));

    /// <summary>Builds the writer from the choices made.</summary>
    /// <returns>The standard stack of writers over the chosen sink and layout.</returns>
    /// <exception cref="InvalidOperationException">The sink or the layout has not been chosen.</exception>
    public IGreetingWriter Build()
    {
        var text = _choices.ToTextWriter();
        return SynchronizedGreetingWriter.Over(NonReentrantGreetingWriter.Over(CompositeGreetingWriter.Of().Then(text)));
    }
}
