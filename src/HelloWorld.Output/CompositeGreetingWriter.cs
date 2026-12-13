using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// A greeting writer that delivers each greeting to several writers in order (the Composite
/// pattern), so a caller holds one <see cref="IGreetingWriter"/> however many destinations
/// there are.
/// </summary>
internal sealed class CompositeGreetingWriter : IGreetingWriter
{
    /// <summary>The writers each greeting is delivered to, in order.</summary>
    private readonly IGreetingWriter[] _writers;

    /// <summary>Creates a composite over the given writers.</summary>
    /// <param name="writers">The writers to deliver to; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writers"/> or one of its elements is <see langword="null"/>.</exception>
    private CompositeGreetingWriter(IGreetingWriter[] writers)
    {
        ArgumentNullException.ThrowIfNull(writers);
        if (Array.Exists(writers, writer => writer is null))
        {
            throw new ArgumentNullException(nameof(writers), "A sequence must not contain null elements.");
        }

        _writers = (IGreetingWriter[])writers.Clone();
    }

    /// <summary>Combines writers into one that delivers to each of them in order.</summary>
    /// <param name="writers">The writers to deliver to; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="writers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeGreetingWriter Of(params IGreetingWriter[] writers) => new(writers);

    /// <summary>Adds a writer to the end of the composite, building it up one destination at a time.</summary>
    /// <param name="writer">The writer to deliver to after the existing ones.</param>
    /// <returns>A new composite with <paramref name="writer"/> appended; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public CompositeGreetingWriter Then(IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        return new CompositeGreetingWriter([.. _writers, writer]);
    }

    /// <inheritdoc />
    /// <exception cref="Exception">A failing writer's exception propagates and later writers are not called.</exception>
    public void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        foreach (var writer in _writers)
        {
            writer.Write(greeting);
        }
    }
}
