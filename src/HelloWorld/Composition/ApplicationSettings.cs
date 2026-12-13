using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// The choices that describe an application to build: which terminal it uses, which greeting it
/// delivers and whether failures are reported. A parameter object (an immutable record) so the
/// builder carries one validated value instead of a growing list of loose fields, and so a
/// change to one choice is a non-destructive copy.
/// </summary>
internal sealed record ApplicationSettings
{
    /// <summary>Creates settings from every choice.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="reportsFailures">Whether failures are reported and turned into an exit code.</param>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> or <paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationSettings(Terminal terminal, IGreetingSource source, bool reportsFailures)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        ArgumentNullException.ThrowIfNull(source);
        Terminal = terminal;
        Source = source;
        ReportsFailures = reportsFailures;
    }

    /// <summary>Where output and failure reports go.</summary>
    public Terminal Terminal { get; }

    /// <summary>Supplies the greeting to deliver.</summary>
    public IGreetingSource Source { get; }

    /// <summary>Whether failures are reported and turned into an exit code.</summary>
    public bool ReportsFailures { get; }

    /// <summary>The defaults for a terminal: the domain's default greeting, failures not reported.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <returns>Default settings over <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static ApplicationSettings For(Terminal terminal) => new(terminal, Greeting.HelloWorld, reportsFailures: false);

    /// <summary>Copies the settings with a different greeting source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>New settings; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationSettings WithSource(IGreetingSource source) => new(Terminal, source, ReportsFailures);

    /// <summary>Copies the settings with failure reporting switched on.</summary>
    /// <returns>New settings that report failures; this instance is unchanged.</returns>
    public ApplicationSettings WithFailureReporting() => new(Terminal, Source, reportsFailures: true);

    /// <summary>
    /// Creates the factory for the core greeting application these settings describe: the chosen
    /// source, delivered by the chosen terminal's greeting writer, before any decoration.
    /// </summary>
    /// <returns>An undecorated greeting application factory.</returns>
    public GreetingApplicationFactory ToGreetingFactory() => new(Source, Terminal.GreetingWriter());

    /// <summary>
    /// Assembles the complete factory these settings describe: the core greeting factory with every
    /// requested decorator stage folded over it, innermost first. The settings own this because they
    /// alone know which stages their choices imply.
    /// </summary>
    /// <returns>The decorated factory, or the plain greeting factory when no stage is requested.</returns>
    public IApplicationFactory Assemble()
    {
        IApplicationFactory factory = ToGreetingFactory();
        foreach (var stage in Stages())
        {
            factory = stage.Decorate(factory);
        }

        return factory;
    }

    /// <summary>The decorator stages the choices call for, innermost first.</summary>
    /// <returns>The stages to apply in order; empty when nothing is requested.</returns>
    private IEnumerable<IApplicationFactoryDecorator> Stages()
    {
        if (ReportsFailures)
        {
            yield return new FailureReportingDecorator(Terminal);
        }
    }
}
