using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;
namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// Assembles the layers every stream source gets before it is used, in one place, as
/// <see cref="TerminalSourceStack"/> does for terminal sources: today the check that the source
/// really supplies streams. The console source asks the stack for "a source, made safe" instead of
/// choosing decorators itself, so a layer added later is added once.
/// </summary>
internal static class StreamSourceStack
{
    /// <summary>Wraps a stream source in the standard layers.</summary>
    /// <param name="source">The source to make safe.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s streams and verifies they exist.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static IStreamSource Safe(IStreamSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var checkedStreams = CheckedStreamSource.Over(source);
        return checkedStreams;
    }
}
