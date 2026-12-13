using HelloWorld.Application;

namespace HelloWorld.Composition;

/// <summary>
/// The process-level host of an application: asks an <see cref="IApplicationFactory"/> for a
/// fresh application and runs it to completion. Gives the entry point a single object to
/// start ("the host") instead of chaining factory creation and execution itself, and is the
/// one place that decides when the application is built relative to when it runs.
/// </summary>
internal sealed class ApplicationHost
{
    /// <summary>Builds the application each time the host runs.</summary>
    private readonly IApplicationFactory _factory;

    /// <summary>Creates a host that runs applications built by the given factory.</summary>
    /// <param name="factory">Builds the application to run.</param>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public ApplicationHost(IApplicationFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    /// <summary>Creates the host for the real process: the console application on standard output and error.</summary>
    /// <returns>A host over <see cref="ConsoleApplicationFactory.Standard"/>.</returns>
    public static ApplicationHost Console() => new(ConsoleApplicationFactory.Standard());

    /// <summary>
    /// Builds a new application without running it, separating the "compose" phase from the
    /// "execute" phase so each can be reasoned about (and tested) on its own.
    /// </summary>
    /// <returns>A fresh, ready-to-run application from the host's factory.</returns>
    public IApplication Prepare() => _factory.Create();

    /// <summary>Prepares a new application and runs it.</summary>
    /// <returns>The outcome of the application, which the entry point returns as the process exit code.</returns>
    public ExitCode Run() => Prepare().Run();
}
