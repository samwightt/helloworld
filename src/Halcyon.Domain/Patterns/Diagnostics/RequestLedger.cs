namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Keeps the count of requests a component has been asked to handle and how many of them failed,
/// safely across threads, and words the position of a failure with <see cref="RequestHistory"/>.
/// The checking layers each used to carry two counters and the arithmetic that turns them into a
/// message; holding that here means every layer counts the same way (the failure count is taken
/// at the moment of failure, so concurrent failures are numbered once each).
/// </summary>
internal sealed class RequestLedger
{
    /// <summary>How many requests have been begun; bumped with <see cref="Interlocked"/>.</summary>
    private long _requests;

    /// <summary>How many requests have failed; bumped with <see cref="Interlocked"/>.</summary>
    private long _failures;

    /// <summary>Records that a request has begun.</summary>
    /// <returns>Its sequence number, counting from 1.</returns>
    public long Begin() => Interlocked.Increment(ref _requests);

    /// <summary>Records that a request failed and words where it fell.</summary>
    /// <param name="sequence">The number <see cref="Begin"/> returned for the request.</param>
    /// <returns>The text <see cref="RequestHistory.Say"/> gives for the request: empty for a first request that is the first failure.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is below 1.</exception>
    public string Failed(long sequence) => RequestHistory.Say(sequence, Interlocked.Increment(ref _failures) - 1);

    /// <summary>How many requests have failed so far.</summary>
    public long Failures => Interlocked.Read(ref _failures);
}
