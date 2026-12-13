namespace HelloWorld.Application;

/// <summary>
/// The outcome of running an <see cref="IApplication"/>, as the process exit code
/// the operating system sees. A value object so "success" and "failure" are named
/// concepts rather than magic integers returned from the entry point.
/// </summary>
public sealed record ExitCode
{
    /// <summary>The application completed normally (process exit code 0).</summary>
    public static ExitCode Success { get; } = new(0);

    /// <summary>The application failed (process exit code 1).</summary>
    public static ExitCode Failure { get; } = new(1);

    /// <summary>Creates an exit code with the given process value.</summary>
    /// <param name="value">The integer the process exits with.</param>
    public ExitCode(int value) => Value = value;

    /// <summary>The integer the process exits with.</summary>
    public int Value { get; }

    /// <summary>Whether this code means the application succeeded.</summary>
    public bool IsSuccess => Value == 0;

    /// <summary>
    /// Converts an exit code to the integer the process exits with, so the entry point
    /// can return a <see cref="ExitCode"/> directly instead of reaching into <see cref="Value"/>.
    /// </summary>
    /// <param name="code">The exit code to convert.</param>
    /// <returns>The process exit value of <paramref name="code"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="code"/> is <see langword="null"/>.</exception>
    public static implicit operator int(ExitCode code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return code.Value;
    }

    /// <summary>Returns the numeric exit code as text.</summary>
    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
