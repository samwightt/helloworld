using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;

namespace Halcyon.Application.Failures.Reporting;

/// <summary>Reports each failure, rendered by an <see cref="IFailureFormatter"/>, as one line on an <see cref="ILineSink"/>.</summary>
internal sealed class TextFailureReporter : FormattedLineWriter<Exception>, IFailureReporter
{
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
    public TextFailureReporter(ILineSink output, IFailureFormatter formatter) : base(output, formatter)
    {
    }

    /// <inheritdoc />
    public void Report(Exception failure) => WriteFormatted(failure);
}
