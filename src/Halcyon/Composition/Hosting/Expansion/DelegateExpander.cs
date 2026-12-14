namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>An <see cref="IArgumentExpander"/> that is a function, so each existing expander is adapted in one line.</summary>
/// <param name="expand">The function that does the rewriting.</param>
internal sealed class DelegateExpander(Func<IReadOnlyList<string>, ProcessContext, ExpansionResult> expand) : IArgumentExpander
{
    /// <summary>The function this expander runs.</summary>
    private readonly Func<IReadOnlyList<string>, ProcessContext, ExpansionResult> expand = expand ?? throw new ArgumentNullException(nameof(expand), "An expander needs a function to run.");

    /// <summary>Runs the function.</summary>
    /// <param name="args">The arguments to rewrite.</param>
    /// <param name="context">The process's surroundings.</param>
    /// <returns>What the function returned.</returns>
    public ExpansionResult Expand(IReadOnlyList<string> args, ProcessContext context) => expand(args, context);
}
