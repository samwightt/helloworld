using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Requests;
namespace Halcyon.Application.Commands.Decorators;

/// <summary>
/// Decorates an <see cref="ICommand{TResult}"/> so a command that completes without producing a
/// result fails right there, with a clear message, instead of handing a missing result to an exit
/// code policy that cannot say where it came from. The command-side counterpart of the checks on
/// greeting sources and formatters.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal sealed class ResultCheckedCommand<TResult> : CommandDecorator<TResult>
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The command to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    private ResultCheckedCommand(ICommand<TResult> inner) : base(inner)
    {
    }

    /// <summary>Wraps a command so its results are checked.</summary>
    /// <param name="command">The command to check.</param>
    /// <returns>A command that runs <paramref name="command"/> and fails if it produces no result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static ResultCheckedCommand<TResult> Over(ICommand<TResult> command) => new(command);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped command returned no result.</exception>
    protected override TResult Review(TResult result)
    {
        var request = _ledger.Begin();
        return result ?? throw NoResultFrom(Inner, _ledger.Failed(request)).ToException();
    }

    /// <summary>Words the failure of a command that completes without a result, naming the command chain and where to look.</summary>
    /// <param name="command">The command that produced no result.</param>
    /// <returns>
    /// The breach naming the whole chain of <paramref name="command"/> and the kind of result promised, followed by who to
    /// suspect (<see cref="Decorations.Blame"/>), so a stack of commands says which one.
    /// </returns>
    /// <param name="history">Where the run fell among the runs of this layer (<see cref="RequestLedger.Failed"/>).</param>
    private static Breach NoResultFrom(ICommand<TResult> command, string history) =>
        Breach.Of($"The command {Decorations.Describe(command)} completed without producing a {TypeNames.Of(typeof(TResult))} result. {Decorations.Blame(command, "produced nothing", "dropped the result")}{history}");
}
