namespace HelloWorld.Output;

/// <summary>
/// The two line sinks a process writes to, normal output and error output, created together
/// (a value object). Keeping them as one named pair stops the two sinks being swapped as
/// loose arguments and gives "make both sinks the same way" a single home.
/// </summary>
internal sealed record LineSinkPair
{
    /// <summary>Creates a pair from two existing sinks.</summary>
    /// <param name="output">Receives normal output.</param>
    /// <param name="error">Receives error output.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public LineSinkPair(ILineSink output, ILineSink error)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        Output = output;
        Error = error;
    }

    /// <summary>Receives normal output.</summary>
    public ILineSink Output { get; }

    /// <summary>Receives error output.</summary>
    public ILineSink Error { get; }

    /// <summary>Creates both sinks from a factory, output first.</summary>
    /// <param name="standardOutput">The writer behind the output sink.</param>
    /// <param name="standardError">The writer behind the error sink.</param>
    /// <param name="sinks">Creates the sink over each writer.</param>
    /// <returns>A pair of the sinks <paramref name="sinks"/> creates.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static LineSinkPair Create(TextWriter standardOutput, TextWriter standardError, ILineSinkFactory sinks)
    {
        var checkedSinks = CheckedLineSinkFactory.Over(sinks);
        return new LineSinkPair(checkedSinks.Create(standardOutput), checkedSinks.Create(standardError));
    }

    /// <summary>Builds the terminal that writes to this pair.</summary>
    /// <returns>A terminal whose output and error are this pair's sinks.</returns>
    public Terminal ToTerminal() => Terminal.Over(this);
}
