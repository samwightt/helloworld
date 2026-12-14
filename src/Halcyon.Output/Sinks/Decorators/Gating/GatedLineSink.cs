using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Output.Sinks.Decorators.Gating;

/// <summary>
/// Base for line sink decorators whose whole job is to pass each line through a
/// <see cref="WorkGate"/> (take turns, refuse re-entry, ...). The sink-side counterpart of
/// <see cref="GatedGreetingWriter"/>: "this sink admits its lines through that gate" is written
/// once, and a subclass only chooses its gate, so a new kind of guarded sink needs no write logic.
/// </summary>
internal abstract class GatedLineSink : LineSinkDecorator
{
    /// <summary>The inner sink's <c>WriteLine</c>, behind the gate.</summary>
    private readonly Action<string> _admit;

    /// <summary>Creates a sink that writes through a gate.</summary>
    /// <param name="inner">The sink lines are passed on to.</param>
    /// <param name="gate">The gate each line must pass through.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    protected GatedLineSink(ILineSink inner, WorkGate gate) : base(inner)
    {
        _admit = Argument.NotNull(gate, typeof(GatedLineSink)).Admitting<string>(inner.WriteLine);
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the gate's rule or the wrapped sink throws propagates.</exception>
    protected sealed override void Write(string line) => _admit(line);
}
