using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Output.Failures;
using Halcyon.Domain;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Writers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingWriter"/> so a missing greeting is refused at the outermost
/// door of the writer stack, before any layer beneath it has started: before the lock is taken,
/// before the re-entry flag is raised, before a destination is told anything. Each layer used to
/// rely on whichever check happened to sit below it, so which layer a null greeting failed in
/// depended on the stack's order; with the guard on the outside it always fails the same way,
/// as the same <see cref="ArgumentNullException"/>, whatever is stacked underneath.
/// </summary>
internal sealed class GuardedGreetingWriter : GreetingWriterDecorator
{
    /// <summary>How many non-null greetings were offered to the writer; bumped with <see cref="Interlocked"/>.</summary>
    private long _offered;

    /// <summary>How many greetings failed to write; bumped with <see cref="Interlocked"/>.</summary>
    private long _failed;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The writer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedGreetingWriter(IGreetingWriter inner) : base(inner)
    {
    }

    /// <summary>Wraps a writer so greetings are checked before it sees them.</summary>
    /// <param name="writer">The writer to guard.</param>
    /// <returns>A writer that refuses a missing greeting and otherwise writes with <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static GuardedGreetingWriter Over(IGreetingWriter writer) => new(writer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="GreetingWriteException">A layer or the destination beneath failed, other than fatally; the failure is the cause.</exception>
    public override void Write(Greeting greeting)
    {
        if (greeting is null)
        {
            throw Absence.Cannot("A greeting writer", "write", "greeting", nameof(greeting));
        }

        var sequence = Interlocked.Increment(ref _offered);
        try
        {
            Inner.Write(greeting);
        }
        catch (Exception failure) when (OutputFailure.Dresses<GreetingWriteException>(failure))
        {
            throw new GreetingWriteException(greeting, failure, sequence, Interlocked.Increment(ref _failed) - 1);
        }
    }
}
