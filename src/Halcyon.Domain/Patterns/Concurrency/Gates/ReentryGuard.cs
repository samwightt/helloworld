using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Patterns.Concurrency.Gates;

/// <summary>
/// Runs work that must not be started again while it is still running: a call made from inside the
/// work itself is refused with a named <see cref="Breach"/> instead of recursing until the stack
/// overflows. The flag, the refusal and the guaranteed release, which <see cref="NonReentrantGreetingWriter"/>
/// kept as a field and two private methods, are one object with one job, so any decorator that must
/// not be re-entered can use it. Like that writer, it is deliberately not thread-aware: put it behind
/// an <see cref="ExclusiveGate"/> so any overlap it sees is genuine re-entry.
/// </summary>
internal sealed class ReentryGuard : WorkGate
{
    /// <summary>How a refused re-entry is reported.</summary>
    private readonly Breach _reentered;

    /// <summary>Raised while guarded work is running.</summary>
    private readonly ScopedFlag _running = new();

    /// <summary>Creates a guard that reports re-entry with the given breach.</summary>
    /// <param name="reentered">How a refused re-entry is reported.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reentered"/> is <see langword="null"/>.</exception>
    private ReentryGuard(Breach reentered)
    {
        _reentered = Argument.NotNull(reentered, typeof(ReentryGuard));
    }

    /// <summary>Makes a guard that refuses re-entry with the given breach.</summary>
    /// <param name="reentered">How a refused re-entry is reported.</param>
    /// <returns>A guard with no work running.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reentered"/> is <see langword="null"/>.</exception>
    public static ReentryGuard Reporting(Breach reentered) => new(reentered);

    /// <summary>
    /// Creates a guard for the top of a stack of decorators, whose refusal names the whole stack beneath it and says where the
    /// call that came back in must have started: the innermost object, or one of the decorators between it and the guard.
    /// </summary>
    /// <param name="reentered">The breach the guard reports, without the stack; say it once for the class.</param>
    /// <param name="inner">What the guarded decorator wraps, which is where a loop back into the guard must begin.</param>
    /// <returns>A guard whose refusal is <paramref name="reentered"/> about <paramref name="inner"/>, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static ReentryGuard Beneath(Breach reentered, object inner)
    {
        if (reentered is null)
        {
            throw Absence.Needed("A re-entry guard", "the breach to raise when it is re-entered", nameof(reentered));
        }

        if (inner is null)
        {
            throw Absence.Needed("A re-entry guard", "the object it guards, to name it when it is re-entered", nameof(inner));
        }

        var about = reentered.About(inner);
        var layers = Decorations.Through(inner).Count;
        return Reporting(Breach.Of($"{about.Message} {Decorations.Blame(inner, "called back into the stack", "called back into it")}{Depth(layers)}"));
    }

    /// <summary>Says how deep the stack beneath a guard is, when it is more than the one object.</summary>
    /// <param name="layers">How many objects <see cref="Decorations.Through"/> listed.</param>
    /// <returns>An empty string for a lone object; otherwise a sentence giving the count, "at least" when the listing was cut short at <see cref="Decorations.MostNesting"/>.</returns>
    private static string Depth(int layers)
    {
        if (layers == 1)
        {
            return string.Empty;
        }

        var counted = layers >= Decorations.MostNesting ? "at least " : string.Empty;
        return $" The stack beneath has {counted}{layers} layers.";
    }

    /// <summary>Runs work on a value, refusing if guarded work is already running.</summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work that must not be re-entered.</param>
    /// <exception cref="InvalidOperationException">Guarded work is already running; the message is the guard's breach.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, and the guard can be used again.</exception>
    protected override void Execute<TState>(TState state, Action<TState> work)
    {
        if (!_running.TryHold(state, work))
        {
            throw Breach.Of($"{_reentered.Message} {_running.WhyRefused()}").ToException();
        }
    }
}
