using Halcyon.Composition.Factories;
using Halcyon.Application.Failures.Policies;
using Halcyon.Composition.Support;
using Halcyon.Application;
using Halcyon.Application.Failures;
using Halcyon.Output.Terminals;

namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// Decorates an <see cref="IApplicationFactory"/> so every application it creates
/// is wrapped in a <see cref="FailureHandlingApplication"/> that fails with a chosen
/// <see cref="ExitCode"/> (by default <see cref="ExitCode.Failure"/>).
/// </summary>
internal sealed class FailureHandlingApplicationFactory : WrappingApplicationFactory
{
    /// <summary>Decides how failures of created applications are handled.</summary>
    private readonly IFailurePolicy _policy;

    /// <summary>Creates a decorator whose applications hand failures to the given policy.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <param name="policy">Decides how failures are handled.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureHandlingApplicationFactory(IApplicationFactory inner, IFailurePolicy policy) : base(inner)
    {
        _policy = Require.NotNull(policy, typeof(FailureHandlingApplicationFactory));
    }

    /// <summary>
    /// Wraps a factory so failures of its applications go to a policy: the named, fluent way to say
    /// "guard what this factory creates", mirroring <see cref="FailureHandlingApplication.Guard"/>.
    /// </summary>
    /// <param name="inner">The factory whose applications get wrapped.</param>
    /// <param name="policy">Decides how failures are handled.</param>
    /// <returns>A decorating factory handing failures to <paramref name="policy"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FailureHandlingApplicationFactory Guarding(IApplicationFactory inner, IFailurePolicy policy) =>
        new(inner, policy);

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
        return Guarding(inner, ReportingFailurePolicy.To(Require.NotNull(terminal).Error));
    }

    /// <inheritdoc />
    protected override IApplication Wrap(IApplication application) => FailureHandlingApplication.Guard(application, _policy);
}
