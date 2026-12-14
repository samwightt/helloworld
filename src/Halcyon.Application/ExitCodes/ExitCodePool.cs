using Halcyon.Domain.Text;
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
        _range = Argument.NotNull(range, typeof(ExitCodePool));
        _make = Argument.NotNull(make, typeof(ExitCodePool));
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
        if (made is null || made.Value != wanted)
        {
            throw Breach.Of(Mismatch(wanted, made)).ToException();
        }

        return made;
    }

    /// <summary>Names the maker for a message by the type whose code wrote it.</summary>
    /// <returns>A readable name; never empty.</returns>
    private string MakerName()
    {
        // A lambda lives in a compiler-generated class (named like "<>c__DisplayClass1_0"); name the type that wrote it instead.
        var owner = _make.Method.DeclaringType;
        while (owner is not null && owner.Name.Contains('<', StringComparison.Ordinal))
        {
            owner = owner.DeclaringType;
        }

        return owner is null ? "an unnamed maker" : $"{TypeNames.Of(owner)} lambda";
    }

    /// <summary>Says how a maker failed to make the code it was asked for.</summary>
    /// <param name="wanted">The value the pool asked for.</param>
    /// <param name="made">What the maker returned, if anything.</param>
    /// <returns>A sentence naming the maker, the value asked for and what came back, and whether the wrong code was another pooled value (so it would be shared under the wrong key) or outside the range altogether.</returns>
    private string Mismatch(int wanted, ExitCode? made)
    {
        var maker = MakerName();
        if (made is null)
        {
            return $"The exit code maker ({maker}) was asked for {wanted} but made nothing.";
        }

        var where = _range.Contains(made.Value)
            ? "another value the pool would also have to share, so exit statuses would be mixed up"
            : $"a value outside {_range.Min} to {_range.Max}, which no process can exit with";
        return $"The exit code maker ({maker}) was asked for {wanted} but made {made.Value}, {made.Value - wanted:+#;-#} away: {where}.";
    }

    /// <summary>Hands out the shared exit code for a value.</summary>
    /// <param name="value">The integer the process exits with.</param>
    /// <returns>The same <see cref="ExitCode"/> instance on every call with the same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the pooled range.</exception>
    public ExitCode Get(int value) => _codes.Get(_range.OffsetOf(value));
}
