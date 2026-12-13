using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Reports each failure, rendered by an <see cref="IFailureFormatter"/>, as one line on an <see cref="ILineSink"/>.</summary>
internal sealed class TextFailureReporter : IFailureReporter
{
    /// <summary>Where failure lines are written (e.g. the error stream).</summary>
    private readonly ILineSink _output;

    /// <summary>Renders each failure to the text that gets written.</summary>
    private readonly IFailureFormatter _formatter;

    /// <summary>Creates a reporter that writes <see cref="FailureLayout.Error"/> lines to the given sink.</summary>
    /// <param name="output">The destination for failure lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextFailureReporter(ILineSink output) : this(output, FailureLayout.Error)
    {
    }

    /// <summary>Creates a reporter that writes formatted failures to the given sink.</summary>
    /// <param name="output">The destination for failure lines.</param>
    /// <param name="formatter">Renders each failure to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextFailureReporter(ILineSink output, IFailureFormatter formatter)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(formatter);
        _output = output;
        _formatter = formatter;
    }

    /// <inheritdoc />
    public void Report(Exception failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        _output.WriteLine(_formatter.Format(failure));
    }
}
