namespace Halcyon.Output.Sinks;

/// <summary>A destination that accepts whole lines of text (a terminal, a file, a log, ...).</summary>
public interface ILineSink
{
    /// <summary>Writes one line to the destination.</summary>
    /// <param name="line">The text of the line, without a line terminator.</param>
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    void WriteLine(string line);
}
