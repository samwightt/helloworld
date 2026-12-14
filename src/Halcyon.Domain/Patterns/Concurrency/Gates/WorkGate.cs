using Halcyon.Domain.Patterns.Guarding;
namespace Halcyon.Domain.Patterns.Concurrency.Gates;

/// <summary>
/// Base for objects that decide whether, and how, a piece of work may run: an
/// <see cref="ExclusiveGate"/> makes callers take turns, a <see cref="ReentryGuard"/> refuses
/// work started from inside itself. Each supplies its own <see cref="Run{TState}"/>; the
/// "admit a value that must exist" step that both used to repeat is written here once (a Template
/// Method), so a missing value is rejected before any gate is waited on or marked as running.
/// </summary>
internal abstract class WorkGate
{
    /// <summary>
    /// Runs work that produces a value through the gate, for gates guarding calls that answer
    /// something (an application's exit code, a factory's product) and not only ones that act.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <typeparam name="TResult">The type of value the work produces.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run through the gate.</param>
    /// <returns>What <paramref name="work"/> produced.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the gate refuses with, or <paramref name="work"/> throws, propagates.</exception>
    public TResult Compute<TState, TResult>(TState state, Func<TState, TResult> work)
    {
        if (work is null)
        {
            throw new ArgumentNullException(nameof(work), "A gate cannot compute without the work to compute.");
        }

        var computation = new Computation<TResult>();
        Run((computation, state, work), static pending => pending.computation.Value = pending.work(pending.state));
        return computation.Value!;
    }

    /// <summary>Holds the value a computed piece of work produced, so the gate can run it as plain work.</summary>
    /// <typeparam name="TResult">The type of value produced.</typeparam>
    private sealed class Computation<TResult>
    {
        /// <summary>The value produced; set once the work has run.</summary>
        public TResult? Value { get; set; }
    }

    /// <summary>
    /// Runs work on a value under this gate's rule. Rejecting missing work is the same for every
    /// gate, so it happens here, before the rule is consulted; the rule itself is
    /// <see cref="Execute{TState}"/>.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run under the gate.</param>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> or the gate's rule throws propagates, and the gate stays usable.</exception>
    public void Run<TState>(TState state, Action<TState> work)
    {
        if (work is null)
        {
            throw new ArgumentNullException(nameof(work), "A gate cannot run without the work to run.");
        }

        Execute(state, work);
    }

    /// <summary>The gate's rule: runs work that is known to exist, taking turns, refusing re-entry, or whatever the gate enforces.</summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run; never <see langword="null"/>.</param>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, and the gate stays usable.</exception>
    protected abstract void Execute<TState>(TState state, Action<TState> work);

    /// <summary>
    /// Runs work on a value that must exist, under this gate's rule. The common shape of what the
    /// synchronising and re-entry-guarding decorators do (admit one greeting or line), so each
    /// says "admit this value" and a missing value is rejected before the gate is consulted.
    /// </summary>
    /// <typeparam name="TValue">The type of value admitted.</typeparam>
    /// <param name="value">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run on the value.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the gate's rule or <paramref name="work"/> throws propagates.</exception>
    public void Admit<TValue>(TValue value, Action<TValue> work)
        where TValue : class
    {
        if (value is null)
        {
            throw Absence.Cannot("A gate", "admit", "value", nameof(value));
        }

        Run(value, work);
    }

    /// <summary>
    /// Turns a piece of work into the same work behind this gate: the returned action admits each
    /// value through <see cref="Admit{TValue}"/>. A decorator that guards one target can then build
    /// its guarded entry point once, when it is created, instead of re-stating "admit through this
    /// gate" on every call.
    /// </summary>
    /// <typeparam name="TValue">The type of value admitted.</typeparam>
    /// <param name="work">The work to put behind the gate.</param>
    /// <returns>An action that runs <paramref name="work"/> on a value only as the gate allows.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    public Action<TValue> Admitting<TValue>(Action<TValue> work)
        where TValue : class
    {
        if (work is null)
        {
            throw new ArgumentNullException(nameof(work), "A gate cannot admit a value without the work to do with it.");
        }

        return value => Admit(value, work);
    }
}
