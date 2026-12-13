using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// Wires a greeting application from a greeting source and an <see cref="IGreetingWriter"/>.
/// It depends only on those abstractions: how the greeting is rendered and where it goes
/// is decided by the writer it is handed.
/// </summary>
internal sealed class GreetingApplicationFactory : IApplicationFactory
{
    /// <summary>Supplies the greeting the created application delivers.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting the source supplies.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates a factory for an application with the given greeting source and writer.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApplicationFactory(IGreetingSource source, IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(writer);
        _source = source;
        _writer = writer;
    }

    /// <summary>
    /// Creates the factory for the default "Hello, World!" application on a terminal:
    /// the domain's <see cref="Greeting.HelloWorld"/>, delivered by the terminal's own greeting writer.
    /// </summary>
    /// <param name="terminal">The terminal whose output receives the greeting.</param>
    /// <returns>A factory for the default greeting application.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static GreetingApplicationFactory On(Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        return new GreetingApplicationFactory(Greeting.HelloWorld, terminal.GreetingWriter());
    }

    /// <inheritdoc />
    public IApplication Create() => new GreetingApp(_source, _writer);
}
