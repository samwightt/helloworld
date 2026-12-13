using HelloWorld.Application;

namespace HelloWorld.Composition;

/// <summary>
/// Decorates an <see cref="IApplicationFactory"/> so every application it creates
/// is wrapped in a <see cref="FailureReportingApplication"/>.
/// </summary>
internal sealed class FailureReportingApplicationFactory : IApplicationFactory
{
    /// <summary>The factory whose applications get wrapped.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Told about failures of the created applications.</summary>
    private readonly IFailureReporter _reporter;

    /// <summary>Creates a decorator around the given factory.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="reporter">Told about failures of created applications.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplicationFactory(IApplicationFactory inner, IFailureReporter reporter)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(reporter);
        _inner = inner;
        _reporter = reporter;
    }

    /// <inheritdoc />
    public IApplication Create() => new FailureReportingApplication(_inner.Create(), _reporter);
}
