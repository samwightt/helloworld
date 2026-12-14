namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// One step that rewrites the command line before it is parsed, turning an option that needs the process's
/// surroundings (a file, the input, the clock) into plain arguments, so the parser stays a pure function of its arguments.
/// </summary>
internal interface IArgumentExpander
{
    /// <summary>Rewrites the arguments, using the process's surroundings where the step needs them.</summary>
    /// <param name="args">The arguments as the previous step left them.</param>
    /// <param name="context">The environment, input, clock and file access of the run.</param>
    /// <returns>The rewritten arguments (the same ones when the step has nothing to do), or the problem.</returns>
    ExpansionResult Expand(IReadOnlyList<string> args, ProcessContext context);
}
