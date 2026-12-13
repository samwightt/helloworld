using Halcyon.Application.ExitCodes;
using Halcyon.Output.Sinks;

namespace Halcyon.Application.Failures.Policies;

/// <summary>A failure policy that tells an <see cref="IFailureReporter"/> and then ends with a fixed <see cref="ExitCode"/>.</summary>
internal sealed class ReportingFailurePolicy : IFailurePolicy
{
    /// <summary>Told about each failure.</summary>
    private readonly IFailureReporter _reporter;

    /// <summary>The outcome every handled failure ends with.</summary>
    private readonly ExitCode _code;

    /// <summary>Creates a policy that reports failures and ends with <see cref="ExitCode.Failure"/>.</summary>
    /// <param name="reporter">Told about each failure.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reporter"/> is <see langword="null"/>.</exception>
    public ReportingFailurePolicy(IFailureReporter reporter) : this(reporter, ExitCode.Failure)
    {
    }

    /// <summary>Creates a policy that reports failures and ends with the given code.</summary>
    /// <param name="reporter">Told about each failure.</param>
    /// <param name="code">The outcome every handled failure ends with.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ReportingFailurePolicy(IFailureReporter reporter, ExitCode code)
    {
        ArgumentNullException.ThrowIfNull(reporter);
        ArgumentNullException.ThrowIfNull(code);
        _reporter = reporter;
        _code = code;
    }

    /// <summary>
    /// Creates the standard policy for a destination: failures are written as
    /// <see cref="FailureLayout.Error"/> lines to the sink and end with <see cref="ExitCode.Failure"/>.
    /// Keeps callers from assembling the reporter themselves.
    /// </summary>
    /// <param name="errorOutput">Receives the failure lines.</param>
    /// <returns>A policy reporting to <paramref name="errorOutput"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="errorOutput"/> is <see langword="null"/>.</exception>
    public static ReportingFailurePolicy To(ILineSink errorOutput) =>
        new(new TextFailureReporter(errorOutput));

    /// <inheritdoc />
    public ExitCode Handle(Exception failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        _reporter.Report(failure);
        return _code;
    }
}
