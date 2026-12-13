using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// A greeting writer that delivers each greeting to several writers in order (the Composite
/// pattern), so a caller holds one <see cref="IGreetingWriter"/> however many destinations
/// there are.
/// </summary>
internal sealed class CompositeGreetingWriter : Composite<CompositeGreetingWriter, IGreetingWriter>, IGreetingWriter
{
    /// <summary>Creates a composite over a fanout of writers.</summary>
    /// <param name="writers">The writers to deliver to.</param>
    private CompositeGreetingWriter(Fanout<IGreetingWriter> writers) : base(writers)
    {
    }

    /// <inheritdoc />
    protected override CompositeGreetingWriter Create(Fanout<IGreetingWriter> members) => new(members);

    /// <summary>Combines writers into one that delivers to each of them in order.</summary>
    /// <param name="writers">The writers to deliver to; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="writers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeGreetingWriter Of(params IGreetingWriter[] writers) => new(Fanout<IGreetingWriter>.Of(writers));

    /// <inheritdoc />
    /// <exception cref="Exception">A failing writer's exception propagates and later writers are not called.</exception>
    public void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        Members.Each(greeting, static (writer, written) => writer.Write(written));
    }
}
