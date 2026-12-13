using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Greets a configured recipient using whichever greeter and writer it is given.</summary>
public sealed class GreetingApp : IApplication
{
    /// <summary>Creates the greeting for <see cref="_recipient"/>.</summary>
    private readonly IGreeter _greeter;

    /// <summary>Delivers the greeting once it has been created.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>The recipient greeted every time the app runs.</summary>
    private readonly Recipient _recipient;

    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="greeter">Creates the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <param name="recipient">Who to greet.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreeter greeter, IGreetingWriter writer, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(recipient);
        _greeter = greeter;
        _writer = writer;
        _recipient = recipient;
    }

    /// <inheritdoc />
    public void Run() => _writer.Write(_greeter.Greet(_recipient));
}
