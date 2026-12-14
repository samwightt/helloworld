using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Observation;

/// <summary>
/// One run of an application under observation, as an object (a Command with a fixed protocol):
/// the observer is told the run is starting, the application runs, and the observer is told how
/// it ended. The protocol used to be a default method on <see cref="IApplicationObserver"/>, an
/// interface that should only declare what an observer hears; as its own type the order of the
/// milestones is stated once, each step has a name, and a run can be created, passed around and
/// tested without any observer implementation.
/// </summary>
internal sealed class ObservedRun
{
    /// <summary>The application that is run.</summary>
    private readonly IApplication _application;

    /// <summary>Told about the run's milestones.</summary>
    private readonly IApplicationObserver _observer;

    /// <summary>How far this run has got; it only ever moves forward, one stage at a time.</summary>
    private RunPhase _phase = RunPhase.Pending;

    /// <summary>The stage the run was in when something threw, or <see langword="null"/> while it has not failed.</summary>
    private RunPhase? _failedIn;

    /// <summary>Creates a run of an application under an observer.</summary>
    /// <param name="application">The application to run.</param>
    /// <param name="observer">Told when the run starts and finishes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ObservedRun(IApplication application, IApplicationObserver observer)
    {
        _application = Require.NotNull(application);
        _observer = Require.NotNull(observer);
    }

    /// <summary>Sets up a run of an application under an observer, without starting it.</summary>
    /// <param name="application">The application to run.</param>
    /// <param name="observer">Told when the run starts and finishes.</param>
    /// <returns>A run that has not started yet.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ObservedRun Of(IApplication application, IApplicationObserver observer) => new(application, observer);

    /// <summary>
    /// Carries out the run: announces it, runs the application, and reports the outcome.
    /// </summary>
    /// <returns>The exit code the application ended with, unchanged.</returns>
    /// <exception cref="Exception">Whatever the application or the observer throws propagates; the outcome is not reported after a failure.</exception>
    public ExitCode Execute()
    {
        try
        {
            Announce();
            var outcome = Perform();
            Conclude(outcome);
            return outcome;
        }
        catch (Exception) when (RecordFailure())
        {
            throw;
        }
    }

    /// <summary>Notes the stage a failure happened in, for an exception filter, without catching anything.</summary>
    /// <returns>Always <see langword="false"/>, so the exception carries on unchanged.</returns>
    private bool RecordFailure()
    {
        _failedIn ??= _phase;
        return false;
    }

    /// <summary>Tells the observer the application is about to run.</summary>
    private void Announce()
    {
        Enter(RunPhase.Announcing);
        _observer.Starting();
    }

    /// <summary>Runs the application.</summary>
    /// <returns>The exit code the application ended with.</returns>
    private ExitCode Perform()
    {
        Enter(RunPhase.Performing);
        return _application.Run();
    }

    /// <summary>Tells the observer how the application ended.</summary>
    /// <param name="outcome">The exit code the application ended with.</param>
    private void Conclude(ExitCode outcome)
    {
        Enter(RunPhase.Concluding);
        _observer.Finished(outcome);
    }

    /// <summary>Moves the run to its next stage, refusing any other move, so a run is announced, performed and concluded once each, in that order.</summary>
    /// <param name="next">The stage being entered; it must be the one right after the current stage.</param>
    /// <exception cref="InvalidOperationException">The run is not at the stage before <paramref name="next"/> (such as a run executed a second time), or an earlier stage failed.</exception>
    private void Enter(RunPhase next)
    {
        Breach.Of($"An observed run that failed while {_failedIn} cannot be carried on. It was asked to enter {next}.")
            .UnlessHolds(_failedIn is null);
        Breach.Of($"An observed run goes through its stages once, in order. It was asked to enter {next} while {_phase}, which may {_phase.WhatMayFollow()}.")
            .UnlessHolds(next.Follows(_phase));
        _phase = next;
    }
}
