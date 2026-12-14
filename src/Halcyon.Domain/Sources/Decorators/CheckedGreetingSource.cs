using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Sources.Decorators;

using Halcyon.Domain.Sources;
using Halcyon.Domain.Patterns.Requests;

/// <summary>
/// Decorates an <see cref="IGreetingSource"/> so a source that breaks its contract by returning
/// no greeting fails loudly at the source, with a clear message, instead of surfacing later as a
/// null reference somewhere downstream.
/// </summary>
internal sealed class CheckedGreetingSource : GreetingSourceDecorator
{
    /// <summary>Counts the pulls and the empty ones, to say which pull failed.</summary>
    private readonly RequestLedger _ledger = new();

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedGreetingSource(IGreetingSource inner) : base(inner)
    {
    }

    /// <summary>Wraps a source so its greetings are checked.</summary>
    /// <param name="source">The source to check.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s greetings, or fails if it supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static CheckedGreetingSource Over(IGreetingSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped source returned no greeting.</exception>
    protected override Greeting Review(Greeting? greeting)
    {
        var pull = _ledger.Begin();
        return greeting ?? throw NoGreeting(pull).ToException();
    }

    /// <summary>Words the failure of a source that returns no greeting, naming the chain, where to look and when it happened.</summary>
    /// <param name="pull">Which pull this was, counting from 1.</param>
    /// <returns>The breach naming the wrapped object's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>) and, after the first pull, the history (<see cref="RequestHistory"/>).</returns>
    private Breach NoGreeting(long pull) =>
        Breach.Of($"The greeting source {Decorations.Describe(Inner)} returned no greeting. {Decorations.Blame(Inner, "returned nothing", "dropped the greeting")}{_ledger.Failed(pull)}");
}
