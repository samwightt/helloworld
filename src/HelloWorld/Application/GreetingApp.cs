using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Delivers whatever greeting its source supplies using its writer.</summary>
internal sealed class GreetingApp : IApplication
{
    /// <summary>Supplies the greeting to deliver.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting once it has been supplied.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(writer);
        _source = source;
        _writer = writer;
    }

    /// <inheritdoc />
    public ExitCode Run()
    {
        _writer.Write(_source.Next());
        return ExitCode.Success;
    }
}
