using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Reports failures as a single <c>error: message</c> line on an <see cref="ILineSink"/>.</summary>
internal sealed class TextFailureReporter : IFailureReporter
{
    /// <summary>Where failure lines are written (e.g. the error stream).</summary>
    private readonly ILineSink _output;

    /// <summary>Creates a reporter that writes to the given sink.</summary>
    /// <param name="output">The destination for failure lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextFailureReporter(ILineSink output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <inheritdoc />
    public void Report(Exception failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        _output.WriteLine($"error: {failure.Message}");
    }
}
