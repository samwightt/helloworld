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
    /// <summary>The choices made so far.</summary>
    private readonly ApplicationSettings _settings;

    /// <summary>Creates a builder over the given settings.</summary>
    /// <param name="settings">The choices the built application reflects.</param>
    private ApplicationBuilder(ApplicationSettings settings) => _settings = settings;

    /// <summary>Starts a builder for a terminal: the default greeting, failures not yet reported.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <returns>A builder with default settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static ApplicationBuilder On(Terminal terminal) => new(ApplicationSettings.For(terminal));

    /// <summary>Chooses the greeting the application delivers.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <returns>A new builder with the given source.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Delivering(IGreetingSource source) => new(_settings.WithSource(source));

    /// <summary>Makes the application report failures on the terminal's error sink and exit with failure.</summary>
    /// <returns>A new builder with failure reporting on.</returns>
    public ApplicationBuilder ReportingFailures() => new(_settings.WithFailureReporting());

    /// <summary>Assembles the factory from the chosen settings.</summary>
    /// <returns>A factory for the configured application, wrapped in failure handling if requested.</returns>
    public IApplicationFactory Build()
    {
        IApplicationFactory factory = _settings.ToGreetingFactory();
        foreach (var stage in Stages())
        {
            factory = stage.Decorate(factory);
        }

        return factory;
    }

    /// <summary>The decorator stages the settings call for, innermost first.</summary>
    /// <returns>The stages to apply in order; empty when nothing is requested.</returns>
    private IEnumerable<IApplicationFactoryDecorator> Stages()
    {
        if (_settings.ReportsFailures)
        {
            yield return new FailureReportingDecorator(_settings.Terminal);
        }
    }

    /// <summary>
    /// Assembles the factory and immediately asks it for an application, for callers that only
    /// ever want the finished application and never the factory itself.
    /// </summary>
    /// <returns>A new application built from the chosen settings.</returns>
    public IApplication Create() => Build().Create();
}
