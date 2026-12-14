using Halcyon.Domain.Patterns.Lazy;

namespace Halcyon.Output.Sinks.Decorators;

/// <summary>
/// A line sink that is created the first time a line is written to it (a Virtual Proxy). The
/// terminal's error sink is needed only when something fails, so building its flushing and
/// synchronizing layers for every run that never writes an error is work done for nothing; the proxy
/// defers that work until it is wanted, builds the real sink once, and is safe to share between threads.
/// </summary>
internal sealed class LazyLineSink : ILineSink
{
    /// <summary>The real sink, created on first use.</summary>
    private readonly Assembled<ILineSink> _sink;

    /// <summary>Creates a proxy over the way to make the real sink.</summary>
    /// <param name="creation">Creates the real sink; called at most once.</param>
    /// <exception cref="ArgumentNullException"><paramref name="creation"/> is <see langword="null"/>.</exception>
    private LazyLineSink(Func<ILineSink?> creation)
    {
        _sink = Assembled<ILineSink>.By(Argument.NotNull(creation, typeof(LazyLineSink)));
    }

    /// <summary>Defers the creation of a sink until a line is first written.</summary>
    /// <param name="creation">Creates the real sink; called at most once.</param>
    /// <returns>A sink that creates the real one on first use.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="creation"/> is <see langword="null"/>.</exception>
    public static LazyLineSink Of(Func<ILineSink?> creation) => new(creation);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The creation produced no sink.</exception>
    public void WriteLine(string line)
    {
        Argument.NotNull(line, typeof(LazyLineSink));
        _sink.Value.WriteLine(line);
    }
}
