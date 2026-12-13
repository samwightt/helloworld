using HelloWorld.Domain;

namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="ICommand{TResult}"/> so a command that completes without producing a
/// result fails right there, with a clear message, instead of handing a missing result to an exit
/// code policy that cannot say where it came from. The command-side counterpart of the checks on
/// greeting sources and formatters.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal sealed class ResultCheckedCommand<TResult> : ICommand<TResult>
{
    /// <summary>The breach of a command that completes without a result.</summary>
    private static readonly Breach NoResult = Breach.Of("The command completed without producing a result.");

    /// <summary>The command whose results are checked.</summary>
    private readonly ICommand<TResult> _inner;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The command to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private ResultCheckedCommand(ICommand<TResult> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Wraps a command so its results are checked.</summary>
    /// <param name="command">The command to check.</param>
    /// <returns>A command that runs <paramref name="command"/> and fails if it produces no result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static ResultCheckedCommand<TResult> Over(ICommand<TResult> command) => new(command);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped command returned no result.</exception>
    /// <exception cref="Exception">Whatever the wrapped command throws propagates.</exception>
    public TResult Execute()
    {
        return NoResult.Unmet(_inner.Execute());
    }
}
