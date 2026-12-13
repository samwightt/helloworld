using HelloWorld.Application;

namespace HelloWorld.Composition;

/// <summary>
/// Decorates an <see cref="IApplicationFactory"/> so every application it creates
/// is wrapped in a <see cref="FailureReportingApplication"/> that fails with a chosen
/// <see cref="ExitCode"/> (by default <see cref="ExitCode.Failure"/>).
/// </summary>
internal sealed class FailureReportingApplicationFactory : IApplicationFactory
{
    /// <summary>The factory whose applications get wrapped.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Told about failures of the created applications.</summary>
    private readonly IFailureReporter _reporter;

    /// <summary>The outcome created applications return when they fail.</summary>
    private readonly ExitCode _failureCode;

    /// <summary>Creates a decorator whose applications fail with <see cref="ExitCode.Failure"/>.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="reporter">Told about failures of created applications.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailureReporter reporter)
        : this(inner, reporter, ExitCode.Failure)
    {
    }

    /// <summary>Creates a decorator whose applications fail with the given code.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="reporter">Told about failures of created applications.</param>
    /// <param name="failureCode">The outcome created applications return when they fail.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailureReporter reporter, ExitCode failureCode)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(reporter);
        ArgumentNullException.ThrowIfNull(failureCode);
        _inner = inner;
        _reporter = reporter;
        _failureCode = failureCode;
    }

    /// <inheritdoc />
    public IApplication Create() => new FailureReportingApplication(_inner.Create(), _reporter, _failureCode);
}
