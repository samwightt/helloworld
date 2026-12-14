using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Output.Writers.Assembly;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Validation;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Output.Sinks.Stacking;

/// <summary>
/// The standard layers of the line sink stack, one named instance per concern, so the stack is
/// assembled from vocabulary ("flush, then serialise") rather than from calls to each decorator's
/// constructor.
/// </summary>
internal static class LineSinkLayers
{
    /// <summary>The layer that flushes the stack's writer after every line, so output is visible at once.</summary>
    public static ILineSinkLayer Flushing { get; } = new FlushingLayer();

    /// <summary>The layer that refuses a write started from inside a write, reporting a looping sink by name.</summary>
    public static ILineSinkLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that serialises writes so concurrent callers take turns.</summary>
    public static ILineSinkLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that flushes after every line.</summary>
    private sealed class FlushingLayer() : Named("Flushing"), ILineSinkLayer
    {
        /// <inheritdoc />
        public ILineSink Wrap(ILineSink inner, TextWriter writer) => FlushingLineSink.Over(inner, writer);
    }

    /// <summary>The layer that refuses a write started from inside a write.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), ILineSinkLayer
    {
        /// <inheritdoc />
        public ILineSink Wrap(ILineSink inner, TextWriter writer)
        {
            if (inner is null)
            {
                throw new ArgumentNullException(nameof(inner), $"{TypeNames.Of(this)} has no sink to wrap.");
            }

            if (writer is null)
            {
                throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot wrap a sink without the writer it writes to.");
            }

            return NonReentrantLineSink.Over(inner);
        }
    }

    /// <summary>The layer that serialises writes.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), ILineSinkLayer
    {
        /// <inheritdoc />
        public ILineSink Wrap(ILineSink inner, TextWriter writer)
        {
            if (writer is null)
            {
                throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot wrap a sink without the writer it writes to.");
            }

            return SynchronizedLineSink.Over(inner);
        }
    }

    /// <summary>The layer that refuses a line containing a line break.</summary>
    public static ILineSinkLayer SingleLine { get; } = new SingleLineLayer();

    /// <summary>The layer that keeps every line to one line.</summary>
    private sealed class SingleLineLayer() : Named("SingleLine"), ILineSinkLayer
    {
        /// <inheritdoc />
        public ILineSink Wrap(ILineSink inner, TextWriter writer)
        {
            if (writer is null)
            {
                throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot wrap a sink without the writer it writes to.");
            }

            return SingleLineSink.Over(inner);
        }
    }

    /// <summary>The layer that refuses a line containing a control or invisible formatting character.</summary>
    public static ILineSinkLayer Printable { get; } = new PrintableLayer();

    /// <summary>The layer that keeps every line printable.</summary>
    private sealed class PrintableLayer() : Named("Printable"), ILineSinkLayer
    {
        /// <inheritdoc />
        public ILineSink Wrap(ILineSink inner, TextWriter writer)
        {
            if (writer is null)
            {
                throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot wrap a sink without the writer it writes to.");
            }

            return PrintableLineSink.Over(inner);
        }
    }
}
