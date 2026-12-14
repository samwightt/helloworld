using Halcyon.Output.Terminals;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Terminals.Sources.Decorators;

/// <summary>
/// Base for terminal sources that wrap another <see cref="ITerminalSource"/> and act on the
/// terminal it opens (the Decorator pattern joined to a Template Method). It holds and validates
/// the wrapped source once, as the decorator bases for factories, deliverers, commands and
/// policies do, opens through the wrapped source, and hands the terminal to <see cref="Review"/>. A
/// concrete decorator supplies only what it does with an opened terminal.
/// </summary>
internal abstract class TerminalSourceDecorator : Decorator<ITerminalSource>, ITerminalSource
{
    /// <summary>Stores the wrapped source.</summary>
    /// <param name="inner">The source being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected TerminalSourceDecorator(ITerminalSource inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped source or <see cref="Review"/> throws propagates.</exception>
    public Terminal Open() => Review(Inner.Open());

    /// <summary>Acts on the terminal the wrapped source opened.</summary>
    /// <param name="terminal">What the wrapped source returned, which may be missing if it broke its contract.</param>
    /// <returns>The terminal to hand back to the caller.</returns>
    protected abstract Terminal Review(Terminal? terminal);
}
