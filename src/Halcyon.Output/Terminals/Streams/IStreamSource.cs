using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;
namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// Supplies the pair of text streams a terminal is opened over (the Provider role). Which streams
/// a terminal writes to was fixed inside <see cref="ConsoleTerminalSource"/> by a static call to
/// the console; behind this interface the source asks for streams and the answer can come from
/// the console, a file or a test double without the source changing.
/// </summary>
internal interface IStreamSource
{
    /// <summary>Supplies the streams as they are at this moment.</summary>
    /// <returns>A pair of an output and an error stream.</returns>
    StreamPair Streams();
}
