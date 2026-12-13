using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// Builds the standard greeting writer step by step (the Builder pattern): say where lines go,
/// say how greetings are laid out, then build. Each step returns a new immutable builder, and
/// building before both are chosen fails with a message naming what is missing. The writer it
/// builds is the program's full stack, whose layers and their order belong to
/// <see cref="GreetingWriterStack"/>.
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

    /// <summary>
    /// Builds the standard writer for a sink and a layout in one step, for callers that already
    /// hold both and have nothing to fill in gradually.
    /// </summary>
    /// <param name="output">The sink each line goes to.</param>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>The standard stack of writers over <paramref name="output"/> and <paramref name="formatter"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IGreetingWriter For(ILineSink output, IGreetingFormatter formatter) =>
        new GreetingWriterBuilder(WriterChoices.Of(output, formatter)).Build();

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
        return GreetingWriterStack.Around(_choices.ToTextWriter());
    }
}
