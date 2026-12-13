using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="IGreetingWriter"/> so a delivery that triggers another delivery on the
/// same writer (a destination that writes back into the composite it belongs to, say) fails fast
/// with a clear message instead of recursing until the stack overflows. The check is not
/// thread-aware by design: it sits behind a <see cref="SynchronizedGreetingWriter"/>, whose gate
/// admits one delivery at a time, so any overlap seen here is genuine re-entry.
/// </summary>
internal sealed class NonReentrantGreetingWriter : GreetingWriterDecorator
{
    /// <summary>The breach of delivering again on a writer that is already delivering.</summary>
    private static readonly Breach Reentered = Breach.Of("A greeting writer was re-entered while it was already delivering a greeting.");

    /// <summary>Whether a delivery is currently in progress.</summary>
    private bool _delivering;

    /// <summary>Creates a re-entrancy guard.</summary>
    /// <param name="inner">The writer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingWriter(IGreetingWriter inner) : base(inner)
    {
    }

    /// <summary>Wraps a writer so re-entrant deliveries are refused.</summary>
    /// <param name="writer">The writer to guard.</param>
    /// <returns>A writer that delivers to <paramref name="writer"/> but refuses nested deliveries.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingWriter Over(IGreetingWriter writer) => new(writer);

    /// <summary>
    /// Marks a delivery as started, refusing if one is already in progress. Re-entry is a question
    /// of this one flag, so asking and setting it are one step with one wording for the failure.
    /// </summary>
    /// <exception cref="InvalidOperationException">A delivery is already in progress on this writer.</exception>
    private void Enter()
    {
        Reentered.UnlessHolds(!_delivering);
        _delivering = true;
    }

    /// <summary>Marks the delivery as finished, so the writer can be used again, whether it succeeded or failed.</summary>
    private void Leave() => _delivering = false;

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A delivery is already in progress on this writer.</exception>
    /// <exception cref="Exception">Whatever the wrapped writer throws propagates, and the writer can be used again.</exception>
    public override void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        Enter();
        try
        {
            Inner.Write(greeting);
        }
        finally
        {
            Leave();
        }
    }
}
