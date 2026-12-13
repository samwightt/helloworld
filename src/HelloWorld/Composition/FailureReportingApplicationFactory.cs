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

    /// <summary>Decides how failures of created applications are handled.</summary>
    private readonly IFailurePolicy _policy;

    /// <summary>Creates a decorator whose applications fail with <see cref="ExitCode.Failure"/>.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="reporter">Told about failures of created applications.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailureReporter reporter)
        : this(inner, new ReportingFailurePolicy(reporter))
    {
    }

    /// <summary>Creates a decorator whose applications fail with the given code.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="reporter">Told about failures of created applications.</param>
    /// <param name="failureCode">The outcome created applications return when they fail.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailureReporter reporter, ExitCode failureCode)
        : this(inner, new ReportingFailurePolicy(reporter, failureCode))
    {
    }

    /// <summary>Creates a decorator whose applications hand failures to the given policy.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="policy">Decides how failures are handled.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailurePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(policy);
        _inner = inner;
        _policy = policy;
    }

    /// <inheritdoc />
    public IApplication Create() => new FailureReportingApplication(_inner.Create(), _policy);
}
