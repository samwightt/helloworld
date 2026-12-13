using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// Wires a greeting application that writes to a given <see cref="TextWriter"/>.
/// By default it greets <see cref="Recipient.World"/> with <see cref="Salutation.Hello"/>,
/// but the greeter and recipient can be supplied, so the choice of concrete
/// types and values lives in one testable class rather than in the entry point.
/// </summary>
public sealed class TextApplicationFactory : IApplicationFactory
{
    /// <summary>The destination the created application writes its greeting to.</summary>
    private readonly TextWriter _output;

    /// <summary>Creates the greeting for <see cref="_recipient"/>.</summary>
    private readonly IGreeter _greeter;

    /// <summary>The recipient the created application greets.</summary>
    private readonly Recipient _recipient;

    /// <summary>Creates a factory for the default "Hello, World!" application.</summary>
    /// <param name="output">The destination for the greeting (e.g. <see cref="Console.Out"/>).</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextApplicationFactory(TextWriter output) : this(output, new Greeter(), Recipient.World)
    {
    }

    /// <summary>Creates a factory for an application with the given greeter and recipient.</summary>
    /// <param name="output">The destination for the greeting.</param>
    /// <param name="greeter">Creates the greeting.</param>
    /// <param name="recipient">Who the application greets.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextApplicationFactory(TextWriter output, IGreeter greeter, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(recipient);
        _output = output;
        _greeter = greeter;
        _recipient = recipient;
    }

    /// <inheritdoc />
    public IApplication Create() =>
        new GreetingApp(new RecipientGreetingSource(_greeter, _recipient), new TextGreetingWriter(_output));
}
