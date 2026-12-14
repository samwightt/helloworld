using Halcyon.Output.Terminals.Streams.Stacking;
using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Streams;
namespace Halcyon.Output.Terminals.Sources;

/// <summary>The terminal source for a real process: the console's current standard output and standard error.</summary>
internal sealed class ConsoleTerminalSource : ITerminalSource
{
    /// <summary>The one instance; the source has no state of its own.</summary>
    public static ConsoleTerminalSource Instance { get; } = new();

    /// <summary>Creates the source; private so <see cref="Instance"/> is the only one.</summary>
    private ConsoleTerminalSource()
    {
    }

    /// <summary>Where the streams come from: the console, asked afresh every time.</summary>
    private readonly IStreamSource _streams = StreamSourceStack.Safe(ConsoleStreamSource.Instance);

    /// <summary>Opens a terminal over the console streams as they are at this moment.</summary>
    /// <returns>A terminal over <see cref="Console.Out"/> and <see cref="Console.Error"/>, with serialised sinks.</returns>
    public Terminal Open() => Streams().AsSource().Open();

    /// <summary>
    /// Captures the console's streams as they are at this moment, as a step apart from turning them
    /// into a terminal, so "which streams" can be asked and checked without opening anything.
    /// </summary>
    /// <returns>A pair over <see cref="Console.Out"/> and <see cref="Console.Error"/> as they are now.</returns>
    public StreamPair Streams() => _streams.Streams();
}
