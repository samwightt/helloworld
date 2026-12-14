using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Rounds;

/// <summary>
/// Plays a <see cref="GreetingRequest"/>'s rounds: the header, then each round (its divider, header, greetings and footer),
/// then the footer. Pulled out of <see cref="ConsoleEntryPoint"/> so the sequencing is one focused class that can be
/// tested with fake steps, and the entry point only chooses where the output goes.
/// </summary>
/// <typeparam name="TStep">What one greeting becomes before it is run (in production an <see cref="ApplicationHost"/>).</typeparam>
internal sealed class RoundRunner<TStep> where TStep : class
{
    private readonly Func<GreetingRequest, TStep> _stepFor;
    private readonly Func<TStep, ExitCode> _execute;
    private readonly TextWriter _destination;

    /// <summary>Creates a runner.</summary>
    /// <param name="stepFor">Makes the step that prints one greeting; called once for each distinct list of greetings, so rounds that greet in the same order share their steps.</param>
    /// <param name="execute">Runs one step and says how it went.</param>
    /// <param name="destination">Where the header, footer, dividers and blank lines go: the same place as the greetings.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public RoundRunner(Func<GreetingRequest, TStep> stepFor, Func<TStep, ExitCode> execute, TextWriter destination)
    {
        _stepFor = stepFor ?? throw new ArgumentNullException(nameof(stepFor));
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _destination = destination ?? throw new ArgumentNullException(nameof(destination));
    }

    /// <summary>Plays every round, stopping at the first step that does not succeed.</summary>
    /// <param name="request">Says how many rounds to make, what separates them, and any header and footer.</param>
    /// <returns>The first non-success outcome, or <see cref="ExitCode.Success"/> when every step succeeded. The footer is written only after a success.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public ExitCode Play(GreetingRequest request)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var rounds = StepsByRound(request);

        if (request.Header is not null)
        {
            _destination.WriteLine(request.Header);
        }

        for (var round = 0; round < request.Times; round++)
        {
            WriteLeadIn(request, round);

            foreach (var step in rounds[round])
            {
                var code = _execute(step);
                if (code != ExitCode.Success)
                {
                    return code;
                }
            }

            if (request.RoundFooters.Count > 0)
            {
                _destination.WriteLine(request.RoundFooters[round]);
            }
        }

        if (request.Footer is not null)
        {
            _destination.WriteLine(request.Footer);
        }

        return ExitCode.Success;
    }

    private TStep[][] StepsByRound(GreetingRequest request)
    {
        var built = new Dictionary<object, TStep[]>(ReferenceEqualityComparer.Instance);
        return request.SinglesByRound()
            .Select(singles => built.TryGetValue(singles, out var steps) ? steps : built[singles] = singles.Select(_stepFor).ToArray())
            .ToArray();
    }

    private void WriteLeadIn(GreetingRequest request, int round)
    {
        if (round > 0)
        {
            for (var blank = 0; blank < request.RoundGap; blank++)
            {
                _destination.WriteLine();
            }

            if (request.RoundDividers.Count > 0)
            {
                _destination.WriteLine(request.RoundDividers[round]);
            }
        }

        if (request.RoundHeaders.Count > 0)
        {
            _destination.WriteLine(request.RoundHeaders[round]);
        }
    }
}
