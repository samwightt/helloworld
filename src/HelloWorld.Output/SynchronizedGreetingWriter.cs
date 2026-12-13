using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="IGreetingWriter"/> so one greeting is delivered at a time across all of
/// the writer's destinations: concurrent callers can never interleave deliveries to a composite's
/// several writers. The line sinks already serialise individual lines; this serialises the whole
/// delivery of a greeting, which matters once a greeting goes to more than one place.
/// </summary>
internal sealed class SynchronizedGreetingWriter : GreetingWriterDecorator
{
    /// <summary>Serialises deliveries.</summary>
    private readonly ExclusiveGate _gate = new();

    /// <summary>Creates a synchronising decorator.</summary>
    /// <param name="inner">The writer whose deliveries are serialised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedGreetingWriter(IGreetingWriter inner) : base(inner)
    {
    }

    /// <summary>Wraps a writer so its deliveries are serialised.</summary>
    /// <param name="writer">The writer to wrap.</param>
    /// <returns>A writer that delivers one greeting at a time to <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static SynchronizedGreetingWriter Over(IGreetingWriter writer) => new(writer);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped writer throws propagates, and the gate is released.</exception>
    public override void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _gate.Run(greeting, Inner.Write);
    }
}
