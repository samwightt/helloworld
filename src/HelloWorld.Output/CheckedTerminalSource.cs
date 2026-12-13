using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ITerminalSource"/> so a source that breaks its contract by opening no
/// terminal fails at the source, with a message naming the problem, instead of handing the
/// application a missing terminal that only fails when something is first written. The same check
/// the greeting source, the formatter and the sink factory have, and the check <see cref="Terminal"/>
/// used to carry inline: the terminal is the thing opened, and "was it really opened" is not its
/// concern.
/// </summary>
internal sealed class CheckedTerminalSource : Decorator<ITerminalSource>, ITerminalSource
{
    /// <summary>The breach of a source that opens nothing.</summary>
    private static readonly Breach NoTerminal = Breach.Of("The terminal source opened no terminal.");

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedTerminalSource(ITerminalSource inner) : base(inner)
    {
    }

    /// <summary>Wraps a source so the terminals it opens are checked.</summary>
    /// <param name="source">The source to check.</param>
    /// <returns>A source that opens <paramref name="source"/>'s terminal, or fails if it opens none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static CheckedTerminalSource Over(ITerminalSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped source opened no terminal.</exception>
    /// <exception cref="Exception">Whatever the wrapped source throws propagates.</exception>
    public Terminal Open() => NoTerminal.Unless(Inner.Open());
}
