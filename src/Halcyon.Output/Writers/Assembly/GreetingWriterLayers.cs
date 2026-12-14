using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// The standard layers of the greeting writer stack, one named instance per concern, so the stack
/// is assembled from vocabulary ("fan out, refuse re-entry, serialise") rather than from calls to
/// each decorator's constructor.
/// </summary>
internal static class GreetingWriterLayers
{
    /// <summary>The layer that makes the writer one destination of a composite, so more can be added later.</summary>
    public static IGreetingWriterLayer Destinations { get; } = new DestinationsLayer();

    /// <summary>The layer that fails clearly when the writer is re-entered while delivering.</summary>
    public static IGreetingWriterLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that refuses a missing greeting before anything beneath it has started.</summary>
    public static IGreetingWriterLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing greetings.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IGreetingWriterLayer
    {
        /// <inheritdoc />
        public IGreetingWriter Wrap(IGreetingWriter inner)
        {
            if (inner is null)
            {
                throw new ArgumentNullException(nameof(inner), $"{TypeNames.Of(this)} has no writer to wrap.");
            }

            return GuardedGreetingWriter.Over(inner);
        }
    }

    /// <summary>The layer that serialises delivery so concurrent callers take turns.</summary>
    public static IGreetingWriterLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that fans delivery out to a composite of writers.</summary>
    private sealed class DestinationsLayer() : Named("Destinations"), IGreetingWriterLayer
    {
        /// <inheritdoc />
        public IGreetingWriter Wrap(IGreetingWriter inner) => CompositeGreetingWriter.Over(inner);
    }

    /// <summary>The layer that refuses re-entrant delivery.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IGreetingWriterLayer
    {
        /// <inheritdoc />
        public IGreetingWriter Wrap(IGreetingWriter inner) => NonReentrantGreetingWriter.Over(inner);
    }

    /// <summary>The layer that serialises delivery.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), IGreetingWriterLayer
    {
        /// <inheritdoc />
        public IGreetingWriter Wrap(IGreetingWriter inner) => SynchronizedGreetingWriter.Over(inner);
    }
}
