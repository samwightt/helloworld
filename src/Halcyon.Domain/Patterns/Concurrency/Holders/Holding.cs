using System.Diagnostics;

namespace Halcyon.Domain.Patterns.Concurrency.Holders;

/// <summary>
/// Who is inside a gate or flag and since when, kept as one immutable record so that a caller who is
/// refused can read the thread and the start time together. The exclusive gate and the scoped flag both
/// used to keep the thread and the timestamp in two fields that were written one after the other, so a
/// refused caller could see one from before and the other from after; publishing a single object makes
/// the pair consistent.
/// </summary>
internal sealed class Holding
{
    /// <summary>The thread that is inside.</summary>
    private readonly Thread _thread;

    /// <summary>When it went in, as a <see cref="Stopwatch"/> timestamp.</summary>
    private readonly long _since;

    /// <summary>How many times the holder has gone in without coming out (it can re-enter the gate it holds); read by refused callers.</summary>
    private int _depth = 1;

    /// <summary>Creates the record.</summary>
    /// <param name="thread">The thread that is inside.</param>
    /// <param name="since">When it went in.</param>
    private Holding(Thread thread, long since)
    {
        _thread = thread;
        _since = since;
    }

    /// <summary>Records that the calling thread has just gone in.</summary>
    /// <returns>A record naming the calling thread and the current time.</returns>
    public static Holding ByCurrentThread() => new(Thread.CurrentThread, Stopwatch.GetTimestamp());

    /// <summary>Records that the holder went in again without leaving.</summary>
    public void Nest() => Interlocked.Increment(ref _depth);

    /// <summary>Records that the holder left one of the times it went in.</summary>
    public void Unnest() => Interlocked.Decrement(ref _depth);

    /// <summary>Whether the thread that is inside is the one asking.</summary>
    public bool IsCurrentThread => ReferenceEquals(_thread, Thread.CurrentThread);

    /// <summary>How long the holder has been inside.</summary>
    public TimeSpan Elapsed => Stopwatch.GetElapsedTime(_since);

    /// <summary>Says who is inside and for how long, for a failure message.</summary>
    /// <returns>"thread 7 (greeter) for 1.25 seconds", with ", nested 2 deep" added when the holder has gone in more than once.</returns>
    public string Describe()
    {
        var depth = Volatile.Read(ref _depth);
        var nested = depth > 1 ? $", nested {depth} deep" : string.Empty;
        return $"{ThreadLabel.Of(_thread)} for {Elapsed.TotalSeconds:0.###} seconds{nested}";
    }
}
