using Halcyon.Output.Sinks.Stacking;

namespace Halcyon.Output.Sinks.Factories;

/// <summary>The production sink factory: every sink serialises its writes with a lock, so concurrent writers never interleave lines.</summary>
internal sealed class SynchronizedLineSinkFactory : ILineSinkFactory
{
    /// <summary>The one instance; the factory has no state.</summary>
    public static SynchronizedLineSinkFactory Instance { get; } = new();

    /// <summary>Creates the factory; private so <see cref="Instance"/> is the only one.</summary>
    private SynchronizedLineSinkFactory()
    {
    }

    /// <inheritdoc />
    public ILineSink Create(TextWriter writer) => LineSinkStack.For(writer);
}
