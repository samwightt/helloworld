namespace HelloWorld.Output;

/// <summary>
/// Assembles the program's full greeting writer around a text writer, in one place: the text
/// writer sits inside a composite (so more destinations can be added later), inside a re-entrancy
/// guard, inside a synchronising decorator. The order matters (the guard's flag is only safe to
/// read because the gate outside it admits one delivery at a time), and knowing it is this class's
/// whole job, as <see cref="LineSinkStack"/> does for sinks. The builder keeps what was chosen; the
/// stack keeps how the choices are layered.
/// </summary>
internal static class GreetingWriterStack
{
    /// <summary>Builds the standard stack of writers around a text writer.</summary>
    /// <param name="text">The writer that renders and writes each greeting.</param>
    /// <returns>A synchronised, re-entrancy-guarded composite whose only destination is <paramref name="text"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static IGreetingWriter Around(IGreetingWriter text)
    {
        var destinations = CompositeGreetingWriter.Of().Then(text);
        var guarded = NonReentrantGreetingWriter.Over(destinations);
        return SynchronizedGreetingWriter.Over(guarded);
    }
}
