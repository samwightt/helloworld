using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// The single unit of work the application performs: take the next greeting from a source and
/// hand it to a writer (the Command pattern). Keeping it apart from <see cref="GreetingApp"/>
/// separates "what is done" from "how the process reports the outcome of doing it".
/// </summary>
internal sealed class DeliverGreetingCommand
{
    /// <summary>Supplies the greeting to deliver.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting once it has been supplied.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates the command from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(IGreetingSource source, IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(writer);
        _source = source;
        _writer = writer;
    }

    /// <summary>Takes the next greeting from the source and writes it.</summary>
    /// <returns>The greeting that was delivered.</returns>
    /// <exception cref="Exception">Whatever the source or the writer throws propagates unchanged.</exception>
    public Greeting Execute()
    {
        var greeting = _source.Next();
        _writer.Write(greeting);
        return greeting;
    }
}
