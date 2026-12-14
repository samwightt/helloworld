using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Output.Writers.Decorators;

/// <summary>
/// Base for greeting writer decorators whose whole job is to pass each delivery through a
/// <see cref="WorkGate"/> (take turns, refuse re-entry, ...). Both such decorators used to repeat
/// the same field and the same one-line <c>Write</c>; here the pairing "this writer admits its
/// greetings through that gate" is written once, and a subclass only chooses its gate.
/// </summary>
internal abstract class GatedGreetingWriter : GreetingWriterDecorator
{
    /// <summary>The inner writer's <c>Write</c>, behind the gate.</summary>
    private readonly Action<Greeting> _admit;

    /// <summary>Creates a writer that delivers through a gate.</summary>
    /// <param name="inner">The writer deliveries are passed on to.</param>
    /// <param name="gate">The gate each delivery must pass through.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    protected GatedGreetingWriter(IGreetingWriter inner, WorkGate gate) : base(inner)
    {
        _admit = Argument.NotNull(gate, typeof(GatedGreetingWriter)).Admitting<Greeting>(inner.Write);
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the gate's rule or the wrapped writer throws propagates.</exception>
    public sealed override void Write(Greeting greeting) => _admit(greeting);
}
