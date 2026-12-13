namespace HelloWorld;

/// <summary>
/// Wires the default "Hello, World!" application to write to a given <see cref="TextWriter"/>.
/// Knows which concrete types and values the real application uses, so that
/// knowledge lives in one testable class rather than in the entry point.
/// </summary>
public sealed class TextApplicationFactory : IApplicationFactory
{
    /// <summary>The destination the created application writes its greeting to.</summary>
    private readonly TextWriter _output;

    /// <summary>Creates a factory whose applications write to the given text writer.</summary>
    /// <param name="output">The destination for the greeting (e.g. <see cref="Console.Out"/>).</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextApplicationFactory(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <inheritdoc />
    public IApplication Create() =>
        new GreetingApp(new Greeter(), new TextGreetingWriter(_output), Recipient.World);
}
