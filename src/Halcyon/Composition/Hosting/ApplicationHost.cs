using Halcyon.Output.Terminals;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Observation.Running;
using Halcyon.Composition.Observation.Observers;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Decoration.Stacking;
using Halcyon.Application.Stacking;
using Halcyon.Composition.Support;
using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Observation;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// The process-level host of an application: asks an <see cref="IApplicationFactory"/> for a
/// fresh application and runs it to completion. Gives the entry point a single object to
/// start ("the host") instead of chaining factory creation and execution itself, and is the
/// one place that decides when the application is built relative to when it runs.
/// </summary>
internal sealed class ApplicationHost
{
    /// <summary>Builds the application each time the host runs.</summary>
    private readonly SafeApplicationFactory _factory;

    /// <summary>Told when a run starts and finishes.</summary>
    private readonly IApplicationObserver _observer;

    /// <summary>Creates a host that runs applications built by the given factory, with nobody observing.</summary>
    /// <param name="factory">Builds the application to run.</param>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public ApplicationHost(IApplicationFactory factory) : this(factory, NullApplicationObserver.Instance)
    {
    }

    /// <summary>Creates a host that runs applications built by the given factory and tells an observer about each run.</summary>
    /// <param name="factory">Builds the application to run.</param>
    /// <param name="observer">Told when a run starts and finishes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ApplicationHost(IApplicationFactory factory, IApplicationObserver observer)
        : this(ApplicationFactoryStack.Safe(factory), observer)
    {
    }

    /// <summary>
    /// Creates a host over a factory that already carries the standard layers, so handing the factory
    /// from one host to the next (as <see cref="Observing"/> does) neither layers it again nor re-checks it.
    /// </summary>
    /// <param name="factory">The layered factory that builds the application to run.</param>
    /// <param name="observer">Told when a run starts and finishes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ApplicationHost(SafeApplicationFactory factory, IApplicationObserver observer)
    {
        if (observer is null)
        {
            throw new ArgumentNullException(nameof(observer), "An application host needs an observer to tell about runs; use the silent one to tell no one.");
        }

        _factory = Require.NotNull(factory, typeof(ApplicationHost));
        _observer = observer;
    }

    /// <summary>Creates the host for the real process: the console application on standard output and error.</summary>
    /// <returns>A host over <see cref="ConsoleApplicationFactory.Standard"/> whose observers are combined in a <see cref="CompositeApplicationObserver"/> (none yet).</returns>
    public static ApplicationHost Console() => new ApplicationHost(ConsoleApplicationFactory.Standard()).Observing(CompositeApplicationObserver.Silent());

    /// <summary>Creates the host for the real process, printing a chosen greeting in a chosen layout.</summary>
    /// <param name="request">What to print, and how.</param>
    /// <returns>A console host like <see cref="Console()"/> that prints <paramref name="request"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public static ApplicationHost Console(GreetingRequest request) =>
        new ApplicationHost(ConsoleApplicationFactory.Standard(request)).Observing(CompositeApplicationObserver.Silent());

    /// <summary>Creates a host that prints a request on a given terminal instead of the console.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <param name="request">What to print, and how.</param>
    /// <returns>A host like <see cref="Console(GreetingRequest)"/> over <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ApplicationHost On(Terminal terminal, GreetingRequest request) =>
        new ApplicationHost(new ConsoleApplicationFactory(terminal, request)).Observing(CompositeApplicationObserver.Silent());

    /// <summary>Copies the host with a different observer, keeping its factory.</summary>
    /// <param name="observer">The observer to tell when applications start and finish.</param>
    /// <returns>A new host over the same factory; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public ApplicationHost Observing(IApplicationObserver observer) => new(_factory, observer);

    /// <summary>
    /// Builds a new application without running it, separating the "compose" phase from the
    /// "execute" phase so each can be reasoned about (and tested) on its own.
    /// </summary>
    /// <returns>A fresh, ready-to-run application from the host's factory.</returns>
    public IApplication Prepare() => ApplicationStack.Safe(_factory.Create());

    /// <summary>
    /// Prepares a new application and runs it, telling the observer before it runs and, if it
    /// completes, after. If the application throws, the exception propagates and
    /// <see cref="IApplicationObserver.Finished"/> is not called.
    /// </summary>
    /// <returns>The outcome of the application, which the entry point returns as the process exit code.</returns>
    public ExitCode Run() => PrepareObserved().Run();

    /// <summary>
    /// Prepares a new application wrapped so the host's observer is told when it starts and
    /// finishes, without running it. Keeps "what gets run" separate from "running it".
    /// </summary>
    /// <returns>A fresh, observed, ready-to-run application.</returns>
    public IApplication PrepareObserved() => ObservedApplication.Observe(Prepare(), _observer);
}
