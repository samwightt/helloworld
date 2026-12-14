using Halcyon.Application.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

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
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The application to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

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
    public override ExitCode Run()
    {
        var request = _ledger.Begin();
        var code = Inner.Run();
        return code ?? throw NoExitCodeFrom(Inner, _ledger.Failed(request)).ToException();
    }

    /// <summary>Words the failure of an application that finishes without an exit code, naming the application and where to look.</summary>
    /// <param name="application">The application that returned no exit code.</param>
    /// <returns>
    /// The breach naming the whole chain of <paramref name="application"/>, then who is to blame: a lone application returned
    /// nothing itself; in a chain, either the innermost application returned nothing or one of the decorators above it dropped the code.
    /// </returns>
    /// <param name="history">Where the run fell among the runs of this layer (<see cref="RequestLedger.Failed"/>).</param>
    private static Breach NoExitCodeFrom(IApplication application, string history)
    {
        return Breach.Of($"The application {Decorations.Describe(application)} finished without an exit code. {Decorations.Blame(application, "returned nothing", "dropped the code")}{history}");
    }
}
