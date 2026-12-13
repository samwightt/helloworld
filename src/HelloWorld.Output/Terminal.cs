namespace HelloWorld.Output;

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
    public Terminal(ILineSink output, ILineSink error)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        Output = output;
        Error = error;
    }

    /// <summary>Creates a terminal that writes to the given text writers.</summary>
    /// <param name="standardOutput">Receives normal output.</param>
    /// <param name="standardError">Receives error output.</param>
    /// <returns>A terminal over line sinks wrapping the two writers.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Terminal Over(TextWriter standardOutput, TextWriter standardError) =>
        new(
            new SynchronizedLineSink(new TextWriterLineSink(standardOutput)),
            new SynchronizedLineSink(new TextWriterLineSink(standardError)));

    /// <summary>Creates a terminal over the process's real standard output and standard error.</summary>
    /// <returns>A terminal writing to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static Terminal Standard() => StreamPair.Standard().ToTerminal();

    /// <summary>
    /// Creates the writer that delivers greetings to this terminal's normal output, so
    /// callers ask the terminal for "a way to greet" instead of assembling one from its sink.
    /// </summary>
    /// <returns>A writer rendering greetings with <see cref="GreetingLayout.Classic"/> onto <see cref="Output"/>.</returns>
    public IGreetingWriter GreetingWriter() => new TextGreetingWriter(Output);

    /// <summary>Where normal output goes.</summary>
    public ILineSink Output { get; }

    /// <summary>Where error output goes.</summary>
    public ILineSink Error { get; }
}
