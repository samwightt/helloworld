using Halcyon.Output.Terminals;
namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// The <see cref="IStreamSource"/> for a real process: whatever the console's output and error
/// streams are at the moment of asking (they can be redirected, so they are read each time and
/// never cached). A stateless singleton.
/// </summary>
internal sealed class ConsoleStreamSource : IStreamSource
{
    /// <summary>The one instance; the source holds no state.</summary>
    public static ConsoleStreamSource Instance { get; } = new();

    /// <summary>Creates the source; use <see cref="Instance"/>.</summary>
    private ConsoleStreamSource()
    {
    }

    /// <inheritdoc />
    public StreamPair Streams() => StreamPair.Standard();
}
