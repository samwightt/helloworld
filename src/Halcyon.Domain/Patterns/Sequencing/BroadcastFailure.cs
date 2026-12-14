using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Lines;

namespace Halcyon.Domain.Patterns.Sequencing;

/// <summary>
/// What a broadcast throws when more than one of its members failed: every failure, each tied to the
/// member it came from, so the caller learns who failed and how many were never affected rather than
/// only the first thing that went wrong.
/// </summary>
internal sealed class BroadcastFailure : AggregateException
{
    /// <summary>Creates the failure; use <see cref="Of"/>.</summary>
    /// <param name="message">The readable summary.</param>
    /// <param name="members">How many members the broadcast had.</param>
    /// <param name="positions">The one-based positions of the members that failed, in visiting order.</param>
    /// <param name="failures">What each failing member threw, in the same order.</param>
    private BroadcastFailure(string message, int members, IReadOnlyList<int> positions, IEnumerable<Exception> failures)
        : base(message, failures)
    {
        Members = members;
        Positions = positions;
    }

    /// <summary>How many failures the message spells out before it summarises the rest as "and N more".</summary>
    public const int MostClauses = 6;

    /// <summary>The longest a single failure's reason may be in the message, in visible characters.</summary>
    public const int LongestReason = 100;

    /// <summary>How many members the broadcast had, failed or not.</summary>
    public int Members { get; }

    /// <summary>The one-based positions of the members that failed, in visiting order.</summary>
    public IReadOnlyList<int> Positions { get; }

    /// <summary>Gathers the failures of a broadcast.</summary>
    /// <param name="members">How many members the broadcast had.</param>
    /// <param name="failed">For each failing member: its one-based position, its type's readable name, and what it threw.</param>
    /// <returns>A failure whose message reads "2 of 4 elements failed: #1 Name: reason. #3 Name: reason."</returns>
    /// <exception cref="ArgumentException"><paramref name="failed"/> is empty or has more entries than <paramref name="members"/>.</exception>
    public static BroadcastFailure Of(int members, IReadOnlyList<(int Position, string Member, Exception Failure)> failed)
    {
        if (failed is null)
        {
            throw Absence.Needed($"A broadcast of {members} members", "the list of members that failed", nameof(failed));
        }
        if (failed.Count == 0 || failed.Count > members)
        {
            throw new ArgumentException($"A broadcast of {members} members cannot have {failed.Count} failures.", nameof(failed));
        }

        var clauses = failed.Take(MostClauses).Select(Clause).ToList();
        if (failed.Count > MostClauses)
        {
            clauses.Add($"and {failed.Count - MostClauses} more.");
        }

        return new BroadcastFailure(
            $"{failed.Count} of {members} elements failed: {string.Join(' ', clauses)}",
            members,
            failed.Select(f => f.Position).ToList(),
            failed.Select(f => f.Failure));
    }

    /// <summary>Words one member's failure as a single short clause, whatever its exception's message looks like.</summary>
    /// <param name="failed">The member's position, readable name and failure.</param>
    /// <returns>"#2 Name: reason." with the reason on one line, cut to <see cref="LongestReason"/> characters, or the exception's type name when it has no message.</returns>
    private static string Clause((int Position, string Member, Exception Failure) failed)
    {
        var reason = LineText.Squeeze(failed.Failure.Message ?? string.Empty, LongestReason).TrimEnd('.', '…');
        var shown = reason.Length == 0 ? TypeNames.Of(failed.Failure) : reason;
        var cut = LineText.Squeeze(failed.Failure.Message ?? string.Empty).Length > LongestReason ? "…" : ".";
        return $"#{failed.Position} {failed.Member}: {shown}{cut}";
    }
}
