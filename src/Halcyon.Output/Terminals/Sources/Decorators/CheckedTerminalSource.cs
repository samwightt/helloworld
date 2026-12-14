using Halcyon.Output.Terminals;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Output.Terminals.Sources.Decorators;

/// <summary>
/// Decorates an <see cref="ITerminalSource"/> so a source that breaks its contract by opening no
/// terminal fails at the source, with a message naming the problem, instead of handing the
/// application a missing terminal that only fails when something is first written. The same check
/// the greeting source, the formatter and the sink factory have, and the check <see cref="Terminal"/>
/// used to carry inline: the terminal is the thing opened, and "was it really opened" is not its
/// concern.
/// </summary>
internal sealed class CheckedTerminalSource : TerminalSourceDecorator
{
    /// <summary>The breach of a source that opens nothing.</summary>

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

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
    protected override Terminal Review(Terminal? terminal)
    {
        var request = _ledger.Begin();
        return terminal ?? throw NoTerminal(request).ToException();
    }

    /// <summary>Words the failure of a source that opens no terminal, naming the source chain and where to look.</summary>
    /// <returns>The breach naming the wrapped source's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoTerminal(long request) =>
        Breach.Of($"The terminal source {Decorations.Describe(Inner)} opened no terminal. {Decorations.Blame(Inner, "opened nothing", "dropped the terminal")}{_ledger.Failed(request)}");
}
