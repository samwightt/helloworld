using Halcyon.Output.Terminals.Sources.Stacking;
using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Factories;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Output.Terminals;

/// <summary>
/// A terminal as the application sees it: one <see cref="ILineSink"/> for normal output and
/// one for errors. Groups the two destinations into a single concept so callers hand over
/// "the terminal" rather than a loose pair of streams, and so only this class knows
/// how a pair of <see cref="TextWriter"/>s becomes line sinks.
/// </summary>
internal sealed class Terminal
{
    /// <summary>Creates a terminal from its two destinations.</summary>
    /// <param name="output">Receives normal output.</param>
    /// <param name="error">Receives error output.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public Terminal(ILineSink output, ILineSink error) : this(new LineSinkPair(output, error))
    {
    }

    /// <summary>The two destinations, held as the pair that already owns validating them.</summary>
    private readonly LineSinkPair _sinks;

    /// <summary>Creates a terminal around a ready-made pair of sinks, the one place they are stored.</summary>
    /// <param name="sinks">The output and error destinations.</param>
    private Terminal(LineSinkPair sinks) => _sinks = sinks;

    /// <summary>Creates a terminal that writes to an already validated pair of sinks.</summary>
    /// <param name="sinks">The output and error destinations.</param>
    /// <returns>A terminal whose <see cref="Output"/> and <see cref="Error"/> are the pair's sinks.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sinks"/> is <see langword="null"/>.</exception>
    public static Terminal Over(LineSinkPair sinks)
    {
        if (sinks is null)
        {
            throw new ArgumentNullException(nameof(sinks), "A terminal cannot be opened over missing sinks.");
        }

        return new Terminal(sinks);
    }

    /// <summary>Creates a terminal that writes to the given text writers.</summary>
    /// <param name="standardOutput">Receives normal output.</param>
    /// <param name="standardError">Receives error output.</param>
    /// <returns>A terminal over line sinks wrapping the two writers.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Terminal Over(TextWriter standardOutput, TextWriter standardError) =>
        Over(standardOutput, standardError, SynchronizedLineSinkFactory.Instance);

    /// <summary>Creates a terminal whose sinks come from the given factory.</summary>
    /// <param name="standardOutput">Receives normal output.</param>
    /// <param name="standardError">Receives error output.</param>
    /// <param name="sinks">Creates the line sink over each writer.</param>
    /// <returns>A terminal over the sinks <paramref name="sinks"/> creates.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Terminal Over(TextWriter standardOutput, TextWriter standardError, ILineSinkFactory sinks)
    {
        return Over(LineSinkPair.Create(standardOutput, standardError, sinks));
    }

    /// <summary>Opens the terminal a source provides, validating the source and the terminal it opens.</summary>
    /// <param name="source">Where the terminal comes from.</param>
    /// <returns>The terminal <paramref name="source"/> opens.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The source opened no terminal.</exception>
    public static Terminal From(ITerminalSource source)
    {
        return TerminalSourceStack.Open(source);
    }

    /// <summary>Creates a terminal over the process's real standard output and standard error.</summary>
    /// <returns>A terminal writing to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static Terminal Standard() => From(ConsoleTerminalSource.Instance);

    /// <summary>
    /// Creates the writer that delivers greetings to this terminal's normal output, so
    /// callers ask the terminal for "a way to greet" instead of assembling one from its sink.
    /// </summary>
    /// <returns>A writer rendering greetings with <see cref="GreetingLayout.Classic"/> onto <see cref="Output"/>.</returns>
    public IGreetingWriter GreetingWriter() => GreetingWriter(GreetingLayout.Classic);

    /// <summary>
    /// Creates a writer that delivers greetings to this terminal's normal output in a chosen layout,
    /// so the look of a greeting can vary without changing where it goes.
    /// </summary>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>A writer rendering greetings with <paramref name="formatter"/> onto <see cref="Output"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public IGreetingWriter GreetingWriter(IGreetingFormatter formatter) =>
        WriterFrom(StandardGreetingWriterFactory.Instance, formatter);

    /// <summary>
    /// Creates a writer for this terminal's normal output through a chosen factory, so which kind
    /// of writer a terminal hands out is the factory's decision and the terminal only supplies
    /// where the writer writes. The standard writer is this with the standard factory.
    /// </summary>
    /// <param name="writers">Makes the writer from this terminal's output and a layout.</param>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>The writer <paramref name="writers"/> creates over <see cref="Output"/>.</returns>
    /// <exception cref="InvalidOperationException">The factory created no writer.</exception>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public IGreetingWriter WriterFrom(IGreetingWriterFactory writers, IGreetingFormatter formatter)
    {
        return GreetingWriterFactoryStack.Create(writers, Output, formatter);
    }

    /// <summary>Where normal output goes.</summary>
    public ILineSink Output => _sinks.Output;

    /// <summary>Where error output goes.</summary>
    public ILineSink Error => _sinks.Error;
}
