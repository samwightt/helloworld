using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;

namespace Halcyon.Output.Writers.Decorators;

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

    /// <summary>
    /// Makes a composite whose only destination is one writer, the shape the standard stack starts
    /// from: later destinations are added with <c>Then</c>. Names "a composite of this one writer" so
    /// callers do not spell it as an empty composite extended by one.
    /// </summary>
    /// <param name="writer">The first, and so far only, destination.</param>
    /// <returns>A composite that delivers each greeting to <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static CompositeGreetingWriter Over(IGreetingWriter writer) => Of().Then(writer);

    /// <inheritdoc />
    /// <exception cref="Exception">A failing writer's exception propagates and later writers are not called.</exception>
    public void Write(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), $"{TypeNames.Of(this)} was asked to write a missing greeting.");
        }

        Broadcast(greeting, static (writer, written) => writer.Write(written));
    }
}
