namespace Halcyon.Composition.Observation.Running;

/// <summary>The one rule about <see cref="RunPhase"/>s: which stage may follow which.</summary>
internal static class RunPhases
{
    /// <summary>Says whether a stage comes directly after another.</summary>
    /// <param name="next">The stage about to be entered.</param>
    /// <param name="current">The stage the run is at.</param>
    /// <returns><see langword="true"/> only when <paramref name="next"/> is the stage right after <paramref name="current"/>; no stage may be skipped, repeated or revisited.</returns>
    public static bool Follows(this RunPhase next, RunPhase current)
    {
        return (int)next == (int)current + 1;
    }

    /// <summary>Says what a run may do once it is at a stage.</summary>
    /// <param name="current">The stage the run is at.</param>
    /// <returns>"enter Announcing" and so on for the stage that may follow, or "do nothing more, the run is complete" after the last stage.</returns>
    public static string WhatMayFollow(this RunPhase current)
    {
        var next = (RunPhase)((int)current + 1);
        return Enum.IsDefined(next) ? $"enter {next}" : "do nothing more, the run is complete";
    }
}
