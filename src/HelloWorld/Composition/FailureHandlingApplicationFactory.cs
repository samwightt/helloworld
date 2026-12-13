using HelloWorld.Application;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// Decorates an <see cref="IApplicationFactory"/> so every application it creates
/// is wrapped in a <see cref="FailureHandlingApplication"/> that fails with a chosen
/// <see cref="ExitCode"/> (by default <see cref="ExitCode.Failure"/>).
/// </summary>
internal sealed class FailureHandlingApplicationFactory : IApplicationFactory
{
    /// <summary>The factory whose applications get wrapped.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Decides how failures of created applications are handled.</summary>
    private readonly IFailurePolicy _policy;

    /// <summary>Creates a decorator whose applications hand failures to the given policy.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="policy">Decides how failures are handled.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureHandlingApplicationFactory(IApplicationFactory inner, IFailurePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(policy);
        _inner = inner;
        _policy = policy;
    }

    /// <summary>
    /// Wraps a factory so failures of its applications are reported on the terminal's error
    /// sink (as <c>error: message</c>) and end with <see cref="ExitCode.Failure"/>.
    /// </summary>
    /// <param name="inner">The factory whose applications get wrapped.</param>
    /// <param name="terminal">The terminal whose error sink receives failure reports.</param>
    /// <returns>A decorating factory reporting to <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FailureHandlingApplicationFactory ReportingTo(IApplicationFactory inner, Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        return new FailureHandlingApplicationFactory(inner, ReportingFailurePolicy.To(terminal.Error));
    }

    /// <inheritdoc />
    public IApplication Create() => FailureHandlingApplication.Guard(_inner.Create(), _policy);
}
