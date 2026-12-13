using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// A fluent, immutable builder for the application's <see cref="IApplicationFactory"/>: pick the
/// terminal, the greeting to deliver and whether failures are reported, then <see cref="Build"/>.
/// Each step returns a new builder, so a partly configured builder can be shared safely and the
/// order in which the decorator stack is assembled lives in one place rather than in each caller.
/// </summary>
internal sealed class ApplicationBuilder
{
    /// <summary>Where the greeting goes and failures are reported.</summary>
    private readonly Terminal _terminal;

    /// <summary>The greeting the built application delivers.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Whether built applications are wrapped in failure handling.</summary>
    private readonly bool _reportsFailures;

    /// <summary>Creates a builder with every setting given.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <param name="source">The greeting to deliver.</param>
    /// <param name="reportsFailures">Whether failures are reported and turned into an exit code.</param>
    private ApplicationBuilder(Terminal terminal, IGreetingSource source, bool reportsFailures)
    {
        _terminal = terminal;
        _source = source;
        _reportsFailures = reportsFailures;
    }

    /// <summary>Starts a builder for a terminal: the default greeting, failures not yet reported.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <returns>A builder with default settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static ApplicationBuilder On(Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        return new ApplicationBuilder(terminal, Greeting.HelloWorld, reportsFailures: false);
    }

    /// <summary>Chooses the greeting the application delivers.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <returns>A new builder with the given source.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Delivering(IGreetingSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new ApplicationBuilder(_terminal, source, _reportsFailures);
    }

    /// <summary>Makes the application report failures on the terminal's error sink and exit with failure.</summary>
    /// <returns>A new builder with failure reporting on.</returns>
    public ApplicationBuilder ReportingFailures() => new(_terminal, _source, reportsFailures: true);

    /// <summary>Assembles the factory from the chosen settings.</summary>
    /// <returns>A factory for the configured application, wrapped in failure handling if requested.</returns>
    public IApplicationFactory Build()
    {
        IApplicationFactory factory = new GreetingApplicationFactory(_source, _terminal.GreetingWriter());
        return _reportsFailures ? FailureHandlingApplicationFactory.ReportingTo(factory, _terminal) : factory;
    }

    /// <summary>
    /// Assembles the factory and immediately asks it for an application, for callers that only
    /// ever want the finished application and never the factory itself.
    /// </summary>
    /// <returns>A new application built from the chosen settings.</returns>
    public IApplication Create() => Build().Create();
}
