using Halcyon.Application.ExitCodes;
namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>The policy that reports the same exit code whatever the command produced.</summary>
/// <typeparam name="TResult">What the command produced; it is ignored.</typeparam>
internal sealed class FixedExitCodePolicy<TResult> : IExitCodePolicy<TResult>
{
    /// <summary>The exit code reported for every result.</summary>
    private readonly ExitCode _code;

    /// <summary>Creates a policy that always reports the given code.</summary>
    /// <param name="code">The exit code to report.</param>
    /// <exception cref="ArgumentNullException"><paramref name="code"/> is <see langword="null"/>.</exception>
    public FixedExitCodePolicy(ExitCode code)
    {
        ArgumentNullException.ThrowIfNull(code);
        _code = code;
    }

    /// <inheritdoc />
    public ExitCode CodeFor(TResult result) => _code;
}
