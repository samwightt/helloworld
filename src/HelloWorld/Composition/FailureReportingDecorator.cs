using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// The stack stage that reports failures: applications of the wrapped factory report an uncaught
/// exception on the terminal's error sink and end with <see cref="HelloWorld.Application.ExitCode.Failure"/>.
/// </summary>
internal sealed class FailureReportingDecorator : FactoryDecoratorBase
{
    /// <summary>Whose error sink receives failure reports.</summary>
    private readonly Terminal _terminal;

    /// <summary>Creates a stage that reports failures to the given terminal.</summary>
    /// <param name="terminal">Whose error sink receives failure reports.</param>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public FailureReportingDecorator(Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        _terminal = terminal;
    }

    /// <inheritdoc />
    protected override IApplicationFactory DecorateCore(IApplicationFactory inner) =>
        FailureHandlingApplicationFactory.ReportingTo(inner, _terminal);
}
