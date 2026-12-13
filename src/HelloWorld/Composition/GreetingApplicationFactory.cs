using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// Wires a greeting application from a greeting source and an <see cref="IGreetingWriter"/>.
/// It depends only on those abstractions: how the greeting is rendered and where it goes
/// is decided by the writer it is handed. The convenience constructor assembles the usual
/// writer over an <see cref="ILineSink"/> and greets <see cref="Recipient.World"/>
/// with <see cref="Salutation.Hello"/>.
/// </summary>
internal sealed class GreetingApplicationFactory : IApplicationFactory
{
    /// <summary>Supplies the greeting the created application delivers.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting the source supplies.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates a factory for the default "Hello, World!" application.</summary>
    /// <param name="output">The destination for the greeting (e.g. one over the console).</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public GreetingApplicationFactory(ILineSink output)
        : this(Greeting.HelloWorld, new TextGreetingWriter(output))
    {
    }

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

    /// <inheritdoc />
    public IApplication Create() => new GreetingApp(_source, _writer);
}
