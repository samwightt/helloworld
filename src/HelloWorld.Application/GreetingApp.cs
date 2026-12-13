using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Delivers whatever greeting its source supplies using its writer.</summary>
internal sealed class GreetingApp : IApplication
{
    /// <summary>The work this application performs each time it runs.</summary>
    private readonly DeliverGreetingCommand _command;

    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer)
    {
        _command = new DeliverGreetingCommand(source, writer);
    }

    /// <inheritdoc />
    public ExitCode Run()
    {
        _command.Execute();
        return ExitCode.Success;
    }
}
