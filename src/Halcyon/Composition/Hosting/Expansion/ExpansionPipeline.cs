using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Runs argument expanders one after another, each seeing what the one before left, and stops at the first problem.
/// A new option that needs the process's surroundings is one more expander in <see cref="Standard"/>, not another
/// block of "run it, check the problem, carry on" in the entry point.
/// </summary>
internal sealed class ExpansionPipeline
{
    /// <summary>The steps, in the order they run.</summary>
    private readonly IReadOnlyList<IArgumentExpander> steps;

    /// <summary>Creates a pipeline.</summary>
    /// <param name="steps">The expanders, in the order they run.</param>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> is <see langword="null"/>.</exception>
    public ExpansionPipeline(IEnumerable<IArgumentExpander> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        this.steps = steps.ToArray();
    }

    /// <summary>
    /// The expanders every run uses: <c>--name @file</c>, <c>--name :user</c>, <c>--name :host</c>, <c>--language auto</c>, <c>--width auto</c>, <c>--timestamp</c>, <c>--name -</c> and
    /// <c>--time-of-day auto</c>, in that order.
    /// </summary>
    public static ExpansionPipeline Standard { get; } = new(
    [
        new DelegateExpander((args, context) =>
        {
            var result = NameFile.Expand(args, context.OpenInputFile);
            return From(result.Args, result.Problem);
        }),
        EnvironmentNameExpander.User,
        EnvironmentNameExpander.Host,
        new LocaleLanguageExpander(),
        new TerminalWidthExpander(),
        new DelegateExpander((args, context) =>
        {
            var result = TimestampOption.Expand(args, context.Now);
            return From(result.Args, result.Problem);
        }),
        new DelegateExpander((args, context) => ExpansionResult.Of(StandardInputNames.Expand(args, context.Input))),
        new DelegateExpander((args, context) => ExpansionResult.Of(AutomaticDayPart.Expand(WithAutoFromEnvironment(args, context), context.Now))),
        new DelegateExpander((args, context) => ExpansionResult.Of(AutomaticWeekday.Expand(args, context.Now))),
    ]);

    /// <summary>Runs every step over the arguments.</summary>
    /// <param name="args">The arguments to rewrite.</param>
    /// <param name="context">The process's surroundings.</param>
    /// <returns>The arguments after every step, or the first problem a step found.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ExpansionResult Run(IReadOnlyList<string> args, ProcessContext context)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(context);

        var current = args;
        foreach (var step in steps)
        {
            var result = step.Expand(current, context);
            if (result.Problem is not null)
            {
                return result;
            }

            current = result.Args!;
        }

        return ExpansionResult.Of(current);
    }

    /// <summary>
    /// Turns <c>HALCYON_TIME_OF_DAY=auto</c> into an explicit <c>--time-of-day auto</c> when no <c>--time-of-day</c> is given, so the
    /// clock-reading step after it resolves it too (environment defaults are only filled in once expansion is over).
    /// </summary>
    private static IReadOnlyList<string> WithAutoFromEnvironment(IReadOnlyList<string> args, ProcessContext context) =>
        args.Contains(CommandLine.TimeOfDayOption)
        || !string.Equals(context.Environment(CommandLine.VariableFor(CommandLine.TimeOfDayOption))?.Trim(), AutomaticDayPart.Marker, StringComparison.OrdinalIgnoreCase)
            ? args
            : [.. args, CommandLine.TimeOfDayOption, AutomaticDayPart.Marker];

    /// <summary>Joins the two halves an existing expander's own result type carries into an <see cref="ExpansionResult"/>.</summary>
    private static ExpansionResult From(IReadOnlyList<string>? args, string? problem) =>
        problem is null ? ExpansionResult.Of(args!) : ExpansionResult.Failed(problem);
}
