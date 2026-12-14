using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Decorates an <see cref="IGreetingWriterFactory"/> so a factory that breaks its contract by
/// creating no writer fails at the factory, with a message naming the problem, instead of handing
/// a terminal's caller a missing writer that only fails when a greeting is first written. The
/// writer-side counterpart of <see cref="CheckedLineSinkFactory"/>, now that
/// <see cref="Terminal.WriterFrom"/> lets any factory be supplied.
/// </summary>
internal sealed class CheckedGreetingWriterFactory : GreetingWriterFactoryDecorator
{
    /// <summary>The breach of a factory that creates nothing.</summary>

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    private CheckedGreetingWriterFactory(IGreetingWriterFactory inner) : base(inner)
    {
    }

    /// <summary>Wraps a factory so the writers it creates are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s writers, or fails if it creates none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedGreetingWriterFactory Over(IGreetingWriterFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory created no writer.</exception>
    protected override IGreetingWriter Review(IGreetingWriter? writer)
    {
        var request = _ledger.Begin();
        return writer ?? throw NoWriter(request).ToException();
    }

    /// <summary>Words the failure of a factory that creates no writer, naming the factory chain and where to look.</summary>
    /// <returns>The breach naming the wrapped factory's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoWriter(long request) =>
        Breach.Of($"The greeting writer factory {Decorations.Describe(Inner)} created no writer. {Decorations.Blame(Inner, "created nothing", "dropped the writer")}{_ledger.Failed(request)}");
}
