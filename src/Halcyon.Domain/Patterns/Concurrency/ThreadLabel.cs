using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Concurrency;

/// <summary>
/// Words which thread a concurrency failure is about, the same way everywhere: a gate that was held too
/// long and a flag that was claimed by a competitor both name the thread that holds them, and a managed
/// thread id alone ("thread 7") says nothing about whether that is a pool worker or a thread somebody
/// named for the job it does.
/// </summary>
internal static class ThreadLabel
{
    /// <summary>Names a thread for a failure message.</summary>
    /// <param name="thread">The thread to name.</param>
    /// <returns>"thread 7", or "thread 7 (worker)" when the thread has been given a name; the name is trimmed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="thread"/> is <see langword="null"/>.</exception>
    public static string Of(Thread thread)
    {
        if (thread is null)
        {
            throw new ArgumentNullException(nameof(thread), "A thread cannot be labelled without the thread, and 'thread' was null.");
        }

        var name = thread.Name;
        return string.IsNullOrWhiteSpace(name) ? $"thread {thread.ManagedThreadId}" : $"thread {thread.ManagedThreadId} ({name.Trim()})";
    }

    /// <summary>Names the calling thread for a failure message.</summary>
    /// <returns>The label of <see cref="Thread.CurrentThread"/>.</returns>
    public static string Current() => Of(Thread.CurrentThread);
}
