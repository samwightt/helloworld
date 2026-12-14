namespace Halcyon.Application.ExitCodes;

/// <summary>
/// The outcome of running an <see cref="IApplication"/>, as the process exit code
/// the operating system sees. A value object so "success" and "failure" are named
/// concepts rather than magic integers returned from the entry point.
/// </summary>
public sealed record ExitCode
{
    /// <summary>The application completed normally (process exit code 0).</summary>
    public static ExitCode Success { get; } = Of(0);

    /// <summary>The application failed (process exit code 1).</summary>
    public static ExitCode Failure { get; } = Of(1);

    /// <summary>
    /// Names an exit code from its process value, so the well-known codes and any custom one are
    /// made the same way and read as "the exit code of N" at the call site.
    /// </summary>
    /// <param name="value">The integer the process exits with.</param>
    /// <returns>An exit code whose <see cref="Value"/> is <paramref name="value"/>.</returns>
    public static ExitCode Of(int value) => ExitCodePool.Shared.Get(value);

    /// <summary>Creates an exit code with the given process value.</summary>
    /// <param name="value">The integer the process exits with.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside <see cref="ExitCodeRange.Process"/>, which an operating system could not report faithfully.</exception>
    public ExitCode(int value)
    {
        Value = ExitCodeRange.Process.Require(value);
    }

    /// <summary>The integer the process exits with.</summary>
    public int Value { get; }

    /// <summary>
    /// Converts an exit code to the integer the process exits with, so the entry point
    /// can return a <see cref="ExitCode"/> directly instead of reaching into <see cref="Value"/>.
    /// </summary>
    /// <param name="code">The exit code to convert.</param>
    /// <returns>The process exit value of <paramref name="code"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="code"/> is <see langword="null"/>.</exception>
    public static implicit operator int(ExitCode code)
    {
        if (code is null)
        {
            throw new ArgumentNullException(nameof(code), "A missing exit code has no process exit value to convert to, and 'code' was null.");
        }
        return code.Value;
    }

    /// <summary>Returns the numeric exit code as text.</summary>
    /// <summary>What the code conventionally means: "success", "failure", "signal 15", or "custom".</summary>
    public string Meaning => ExitCodeMeaning.Of(Value);

    /// <summary>Words the code for a message, with its meaning beside the number.</summary>
    /// <returns>For example "1 (failure)".</returns>
    public string Describe() => $"{this} ({Meaning})";

    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
