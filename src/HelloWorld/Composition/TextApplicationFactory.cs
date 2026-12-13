using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// Wires a greeting application that writes to a given <see cref="TextWriter"/>.
/// By default it greets <see cref="Recipient.World"/> with <see cref="Salutation.Hello"/>,
/// but the greeting source and formatter can be supplied, so the choice of concrete
/// types and values lives in one testable class rather than in the entry point.
/// </summary>
internal sealed class TextApplicationFactory : IApplicationFactory
{
    /// <summary>The destination the created application writes its greeting to.</summary>
    private readonly TextWriter _output;

    /// <summary>Supplies the greeting the created application delivers.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Renders the greeting to the text that is written.</summary>
    private readonly IGreetingFormatter _formatter;

    /// <summary>Creates a factory for the default "Hello, World!" application.</summary>
    /// <param name="output">The destination for the greeting (e.g. <see cref="Console.Out"/>).</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextApplicationFactory(TextWriter output)
        : this(output, new RecipientGreetingSource(Salutation.Hello, Recipient.World), new PlainGreetingFormatter())
    {
    }

    /// <summary>Creates a factory for an application with the given greeting source and formatter.</summary>
    /// <param name="output">The destination for the greeting.</param>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="formatter">Renders the greeting as text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextApplicationFactory(TextWriter output, IGreetingSource source, IGreetingFormatter formatter)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(formatter);
        _output = output;
        _source = source;
        _formatter = formatter;
    }

    /// <inheritdoc />
    public IApplication Create() =>
        new GreetingApp(_source, new TextGreetingWriter(new TextWriterLineSink(_output), _formatter));
}
