namespace Halcyon.Application.ExitCodes;

/// <summary>
/// The span of integers a process can really exit with (a value object that is also a
/// Specification: "which values are valid?" is answered by an object of its own). An exit code used
/// to accept any integer, though an operating system keeps only the low eight bits, so
/// <c>new ExitCode(256)</c> would silently reach the shell as success. Holding the span here means
/// the rule is stated once, with its bounds named, and <see cref="ExitCode"/> only has to ask.
/// </summary>
internal sealed record ExitCodeRange
{
    /// <summary>The range every process exit code must lie in: 0 to 255 inclusive.</summary>
    public static ExitCodeRange Process { get; } = new(0, 255);

    /// <summary>Creates a range from its inclusive bounds.</summary>
    /// <param name="min">The lowest value in the range.</param>
    /// <param name="max">The highest value in the range.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> is below <paramref name="min"/>.</exception>
    private ExitCodeRange(int min, int max)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);
        Min = min;
        Max = max;
    }

    /// <summary>The lowest value in the range.</summary>
    public int Min { get; }

    /// <summary>The highest value in the range.</summary>
    public int Max { get; }

    /// <summary>Every value in the range, lowest first.</summary>
    /// <returns>The integers from <see cref="Min"/> to <see cref="Max"/> inclusive.</returns>
    public IEnumerable<int> Values()
    {
        for (var value = Min; value <= Max; value++)
        {
            yield return value;
        }
    }

    /// <summary>The position of a value within the range, counting from zero.</summary>
    /// <param name="value">The value to locate.</param>
    /// <returns>How far <paramref name="value"/> is above <see cref="Min"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the range.</exception>
    public int OffsetOf(int value) => Require(value) - Min;

    /// <summary>Whether a value lies in the range.</summary>
    /// <param name="value">The value to test.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is between <see cref="Min"/> and <see cref="Max"/>, inclusive.</returns>
    public bool Contains(int value) => value >= Min && value <= Max;

    /// <summary>Returns a value if it lies in the range, and refuses it otherwise.</summary>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">Filled in by the compiler with the argument's expression; names the parameter in the exception.</param>
    /// <returns><paramref name="value"/>, known to lie in the range.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the range.</exception>
    public int Require(int value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (!Contains(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"Must be between {Min} and {Max}.");
        }

        return value;
    }
}
