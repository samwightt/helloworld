using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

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

    /// <summary>Makes the exit code for a value the first time it is asked for.</summary>
    private readonly Func<int, ExitCode> _make;

    /// <summary>One instance per value in the range, indexed by value minus the range's lowest value.</summary>
    private readonly LazyTable<ExitCode> _codes;

    /// <summary>The range the pool covers, which is also what it enforces.</summary>
    private readonly ExitCodeRange _range;

    /// <summary>Builds a pool with room for one exit code for every value of a range; each is created the first time it is asked for.</summary>
    /// <param name="range">The values to pool.</param>
    /// <exception cref="ArgumentNullException"><paramref name="range"/> is <see langword="null"/>.</exception>
    private ExitCodePool(ExitCodeRange range)
        : this(range, static value => new ExitCode(value))
    {
    }

    /// <summary>Builds a pool whose codes come from a given maker, which the pool checks every time it is used.</summary>
    /// <param name="range">The values to pool.</param>
    /// <param name="make">Makes the exit code for a value; it must make a code carrying exactly that value.</param>
    /// <exception cref="ArgumentNullException"><paramref name="range"/> or <paramref name="make"/> is <see langword="null"/>.</exception>
    internal ExitCodePool(ExitCodeRange range, Func<int, ExitCode> make)
    {
        _range = Argument.NotNull(range);
        _make = Argument.NotNull(make);
        _codes = LazyTable<ExitCode>.Of(_range.Count, Create);
    }

    /// <summary>Makes the exit code at a position in the table, and checks it is the one the position stands for.</summary>
    /// <param name="offset">The position, counted from the range's lowest value.</param>
    /// <returns>The new exit code.</returns>
    /// <exception cref="InvalidOperationException">The maker produced a code with a different value, which would hand callers the wrong exit status.</exception>
    private ExitCode Create(int offset)
    {
        var wanted = _range.Min + offset;
        var made = _make(wanted);
        Breach.Of($"The exit code maker was asked for {wanted} but made {made?.Value.ToString() ?? "nothing"}.")
            .UnlessHolds(made is not null && made.Value == wanted);
        return made!;
    }

    /// <summary>Hands out the shared exit code for a value.</summary>
    /// <param name="value">The integer the process exits with.</param>
    /// <returns>The same <see cref="ExitCode"/> instance on every call with the same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the pooled range.</exception>
    public ExitCode Get(int value) => _codes.Get(_range.OffsetOf(value));
}
