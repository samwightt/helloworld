using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Terminals.Sources.Decorators;

/// <summary>
/// Decorates an <see cref="ITerminalSource"/> so it refuses to open a terminal while it is still
/// opening one. A source that builds its terminal by asking itself for another would otherwise
/// recurse until the stack overflowed; with this layer the loop is reported by name, and the
/// shared <see cref="ReentryGuard"/> is released even when opening fails.
/// </summary>
internal sealed class NonReentrantTerminalSource : Decorator<ITerminalSource>, ITerminalSource
{
    /// <summary>The breach of a terminal opened from inside the opening of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("terminal source", "to open a terminal", "opening one");

    /// <summary>Refuses an opening started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The source to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantTerminalSource(ITerminalSource inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a source so it cannot be re-entered.</summary>
    /// <param name="source">The source to guard.</param>
    /// <returns>A source that opens one terminal at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static NonReentrantTerminalSource Over(ITerminalSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A terminal is already being opened.</exception>
    public Terminal Open() => _guard.Compute(Inner, static source => source.Open());
}
