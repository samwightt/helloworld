using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Support;
using Halcyon.Output.Terminals;

namespace Halcyon.Composition.Decoration.Decorators;

/// <summary>
/// The stack stage that reports failures: applications of the wrapped factory report an uncaught
/// exception on the terminal's error sink and end with <see cref="Halcyon.Application.ExitCodes.ExitCode.Failure"/>.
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
        _terminal = Require.NotNull(terminal, typeof(FailureReportingDecorator));
    }

    /// <summary>
    /// Creates the stage for a terminal: the named, intention-revealing way for strategies and
    /// stacks to say "report failures there" without constructing the stage themselves.
    /// </summary>
    /// <param name="terminal">Whose error sink receives failure reports.</param>
    /// <returns>A stage that reports failures to <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static FailureReportingDecorator On(Terminal terminal) => new(terminal);

    /// <inheritdoc />
    protected override IApplicationFactory DecorateCore(IApplicationFactory inner) =>
        FailureHandlingApplicationFactory.ReportingTo(inner, _terminal);
}
