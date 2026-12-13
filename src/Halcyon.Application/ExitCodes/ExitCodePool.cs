using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns;

namespace Halcyon.Application.ExitCodes;

/// <summary>
/// The shared instances of every valid exit code (the Flyweight pattern). An exit code is an
/// immutable value with only 256 possible states, so there is no reason for every
/// <see cref="ExitCode.Of"/> call to allocate a new object and for equal codes to be different
/// instances. The pool builds one per value of <see cref="ExitCodeRange.Process"/> once, and hands
/// the same instance out every time, so <see cref="ExitCode.Success"/> and
/// <c>ExitCode.Of(0)</c> are the very same object.
/// </summary>
internal sealed class ExitCodePool
{
    /// <summary>The one pool, built on first use.</summary>
    public static ExitCodePool Shared { get; } = new(ExitCodeRange.Process);

    /// <summary>One instance per value in the range, indexed by value minus the range's lowest value.</summary>
    private readonly LazyTable<ExitCode> _codes;

    /// <summary>The range the pool covers, which is also what it enforces.</summary>
    private readonly ExitCodeRange _range;

    /// <summary>Builds a pool with room for one exit code for every value of a range; each is created the first time it is asked for.</summary>
    /// <param name="range">The values to pool.</param>
    /// <exception cref="ArgumentNullException"><paramref name="range"/> is <see langword="null"/>.</exception>
    private ExitCodePool(ExitCodeRange range)
    {
        _range = Argument.NotNull(range);
        _codes = LazyTable<ExitCode>.Of(_range.Count, offset => new ExitCode(_range.Min + offset));
    }

    /// <summary>Hands out the shared exit code for a value.</summary>
    /// <param name="value">The integer the process exits with.</param>
    /// <returns>The same <see cref="ExitCode"/> instance on every call with the same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the pooled range.</exception>
    public ExitCode Get(int value) => _codes.Get(_range.OffsetOf(value));
}
