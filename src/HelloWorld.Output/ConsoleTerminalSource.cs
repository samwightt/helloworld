namespace HelloWorld.Output;

/// <summary>The terminal source for a real process: the console's current standard output and standard error.</summary>
internal sealed class ConsoleTerminalSource : ITerminalSource
{
    /// <summary>The one instance; the source has no state of its own.</summary>
    public static ConsoleTerminalSource Instance { get; } = new();

    /// <summary>Creates the source; private so <see cref="Instance"/> is the only one.</summary>
    private ConsoleTerminalSource()
    {
    }

    /// <summary>Opens a terminal over the console streams as they are at this moment.</summary>
    /// <returns>A terminal over <see cref="Console.Out"/> and <see cref="Console.Error"/>, with serialised sinks.</returns>
    public Terminal Open() => StreamPair.Standard().ToTerminal();
}
