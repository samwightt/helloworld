using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

namespace Halcyon.Application.Stacking;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an application that breaks its contract by finishing
/// without an exit code fails at the application, with a message naming the problem, instead of
/// handing the entry point a missing code that only fails when the process tries to exit with it.
/// The check every collaborator beneath the application already has, applied to the application
/// itself, the outermost thing the entry point runs.
/// </summary>
internal sealed class CheckedApplication : ApplicationDecorator
{
    /// <summary>The breach of an application that finishes without an exit code.</summary>
    private static readonly Breach NoExitCode = Breach.Of("The application finished without an exit code.");

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The application to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedApplication(IApplication inner) : base(inner)
    {
    }

    /// <summary>Wraps an application so the exit code it returns is checked.</summary>
    /// <param name="application">The application to check.</param>
    /// <returns>An application that returns <paramref name="application"/>'s exit code, or fails if it returns none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    public static CheckedApplication Over(IApplication application) => new(application);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped application returned no exit code.</exception>
    public override ExitCode Run() => NoExitCode.Unless(Inner.Run());
}
