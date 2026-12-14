using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Requests;

/// <summary>
/// Words where in a component's life a failed request fell ("request 3, after 1 earlier failure"),
/// shared by every failure that carries the position so they all validate and phrase it the same way.
/// A component that fails on its first-ever request is mis-wired; one that fails later, or keeps
/// failing, has a different problem, and the message should let a reader tell which.
/// </summary>
internal static class RequestHistory
{
    /// <summary>Words the position of a failed request, or nothing when it was the first request and no earlier one failed.</summary>
    /// <param name="sequence">Which request this was, counting from 1.</param>
    /// <param name="earlierFailures">How many requests had already failed.</param>
    /// <returns>An empty string for a first request with no earlier failure, else " (request 3, after 1 earlier failure)".</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is below 1 or <paramref name="earlierFailures"/> is negative.</exception>
    public static string Say(long sequence, long earlierFailures)
    {
        Bounds.AtLeast(sequence, 1L, "A request's sequence number");
        Bounds.NotNegative(earlierFailures, "The count of earlier failures");
        if (sequence == 1 && earlierFailures == 0)
        {
            return string.Empty;
        }

        var after = earlierFailures == 0 ? string.Empty : $", after {earlierFailures} earlier failure{(earlierFailures == 1 ? string.Empty : "s")}";
        return $" (request {sequence}{after})";
    }
}
