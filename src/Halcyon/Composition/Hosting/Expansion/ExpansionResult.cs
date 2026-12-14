namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>What one step of argument expansion produced: the rewritten arguments, or the reason it could not.</summary>
/// <param name="Args">The arguments after the step; <see langword="null"/> when there is a problem.</param>
/// <param name="Problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
internal sealed record ExpansionResult(IReadOnlyList<string>? Args, string? Problem)
{
    /// <summary>Creates a successful result.</summary>
    /// <param name="args">The rewritten arguments.</param>
    /// <returns>A result carrying the arguments and no problem.</returns>
    public static ExpansionResult Of(IReadOnlyList<string> args) => new(args, null);

    /// <summary>Creates a failed result.</summary>
    /// <param name="problem">What was wrong.</param>
    /// <returns>A result carrying the problem and no arguments.</returns>
    public static ExpansionResult Failed(string problem) => new(null, problem);
}
