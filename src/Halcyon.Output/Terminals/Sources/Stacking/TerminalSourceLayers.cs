using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Output.Terminals.Sources.Stacking;

/// <summary>
/// The standard layers of the terminal source stack, one named instance per concern, so the stack is
/// assembled from vocabulary ("checked") rather than from a call to each decorator's factory.
/// </summary>
internal static class TerminalSourceLayers
{
    /// <summary>The layer that refuses to open a terminal from inside the opening of one.</summary>
    public static ITerminalSourceLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant requests.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), ITerminalSourceLayer
    {
        /// <inheritdoc />
        public ITerminalSource Wrap(ITerminalSource inner) => NonReentrantTerminalSource.Over(inner);
    }

    /// <summary>The layer that fails a source which opens no terminal, at the source rather than at first write.</summary>
    public static ITerminalSourceLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks the terminals a source opens.</summary>
    private sealed class CheckedLayer() : Named("Checked"), ITerminalSourceLayer
    {
        /// <inheritdoc />
        public ITerminalSource Wrap(ITerminalSource inner) => CheckedTerminalSource.Over(inner);
    }
}
