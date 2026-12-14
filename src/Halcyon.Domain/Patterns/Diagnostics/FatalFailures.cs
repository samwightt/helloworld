using Halcyon.Domain.Patterns.Guarding;
namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Tells failures a policy can sensibly handle from failures it cannot. A run that fails with an
/// ordinary exception is reported and turned into an exit code; a process that has run out of
/// memory, or whose thread is being torn down, cannot reliably do either, and "handling" it by
/// formatting a message and writing to a stream only hides the real problem or fails again in the
/// middle of the handling. Such failures are left to propagate. A fatal failure wrapped in another
/// (an aggregate of tasks, a type initializer that failed on a missing resource) is still fatal.
/// </summary>
internal static class FatalFailures
{
    /// <summary>
    /// The kinds of failure that are fatal: the process or the runtime is no longer in a state to
    /// handle anything. Held as data, not as a chain of tests, so what counts as fatal is one list to read and extend.
    /// </summary>
    private static readonly Type[] Kinds =
    [
        typeof(OutOfMemoryException),
        typeof(InsufficientMemoryException),
        typeof(ThreadAbortException),
        typeof(AccessViolationException),
        typeof(InvalidProgramException),
        typeof(BadImageFormatException),
        typeof(AppDomainUnloadedException),
    ];

    /// <summary>How deep into wrapped failures to look; a chain longer than this is not an ordinary failure either way.</summary>
    private const int DepthLooked = 16;

    /// <summary>Says whether a failure, or anything it wraps, is one that must not be handled.</summary>
    /// <param name="failure">The failure to classify.</param>
    /// <returns><see langword="true"/> for out-of-memory and thread-abort style failures, however deeply they are wrapped.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Includes(Exception failure)
    {
        if (failure is null)
        {
            throw Absence.Needed("Deciding whether a failure is fatal", "the failure", nameof(failure));
        }
        return Includes(failure, DepthLooked);
    }

    /// <summary>Looks through one level of wrapping, and the levels beneath it.</summary>
    /// <param name="failure">The failure at this level.</param>
    /// <param name="depth">How many more levels may be looked through.</param>
    /// <returns>Whether this failure or any it wraps is fatal.</returns>
    private static bool Includes(Exception failure, int depth)
    {
        if (Kinds.Any(kind => kind.IsInstanceOfType(failure)))
        {
            return true;
        }

        if (depth == 0)
        {
            return false;
        }

        var wrapped = failure is AggregateException aggregate ? aggregate.InnerExceptions : [.. new[] { failure.InnerException }.OfType<Exception>()];
        return wrapped.Any(inner => Includes(inner, depth - 1));
    }
}
