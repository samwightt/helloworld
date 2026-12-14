using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Terminals.Streams.Decorators;

/// <summary>
/// Decorates an <see cref="IStreamSource"/> so threads take turns asking it for streams. The console
/// stream source is a process-wide singleton (<see cref="Sources.ConsoleTerminalSource.Instance"/>)
/// whose re-entrancy guard cannot tell a second thread from a nested call; without this layer outside
/// the guard, two threads opening the console at once would make the second fail with a false
/// "already supplying streams" breach. The lock is re-enterable, so a genuinely nested request on the
/// same thread still reaches the guard and is still reported.
/// </summary>
internal sealed class SynchronizedStreamSource : Decorator<IStreamSource>, IStreamSource
{
    /// <summary>Lets one thread at a time through.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(SynchronizedStreamSource));

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The stream source to share between threads.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedStreamSource(IStreamSource inner) : base(inner)
    {
    }

    /// <summary>Wraps a stream source so threads take turns using it.</summary>
    /// <param name="source">The stream source to share.</param>
    /// <returns>A stream source that supplies streams for one thread at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static SynchronizedStreamSource Over(IStreamSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped source throws propagates, and the turn is given up.</exception>
    public StreamPair Streams() => _gate.Compute(Inner, static source => source.Streams());
}
