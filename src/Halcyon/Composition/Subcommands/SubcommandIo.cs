using Halcyon.Composition.Hosting;

namespace Halcyon.Composition.Subcommands;

/// <summary>What a subcommand may read and write: its two output streams and the process's surroundings (a Parameter Object, so tests supply their own).</summary>
/// <param name="Out">Where results go.</param>
/// <param name="Error">Where problems go.</param>
/// <param name="Context">The environment, input, clock and file access.</param>
internal sealed record SubcommandIo(TextWriter Out, TextWriter Error, ProcessContext Context);
