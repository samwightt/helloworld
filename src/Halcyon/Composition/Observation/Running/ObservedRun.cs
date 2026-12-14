using Halcyon.Composition.Observation;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Composition.Observation.Running;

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

    /// <summary>The stages the run has entered, in order, so a refusal can say how far it got.</summary>
    private readonly List<RunPhase> _entered = [];

    /// <summary>The kind of the first failure the run met, or <see langword="null"/> while none has been.</summary>
    private string? _failure;

    /// <summary>The exit code the application produced, once it has produced one.</summary>
    private ExitCode? _outcome;

    /// <summary>Creates a run of an application under an observer.</summary>
    /// <param name="application">The application to run.</param>
    /// <param name="observer">Told when the run starts and finishes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ObservedRun(IApplication application, IApplicationObserver observer)
    {
        _application = Require.NotNull(application, typeof(ObservedRun));
        _observer = Require.NotNull(observer, typeof(ObservedRun));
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
        catch (Exception failure) when (RecordFailure(failure))
        {
            throw;
        }
    }

    /// <summary>Notes the stage a failure happened in, for an exception filter, without catching anything.</summary>
    /// <returns>Always <see langword="false"/>, so the exception carries on unchanged.</returns>
    private bool RecordFailure(Exception failure)
    {
        if (_failedIn is null)
        {
            _failedIn = _phase;
            _failure = TypeNames.Of(failure);
        }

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
        var outcome = _application.Run();
        _outcome = outcome;
        return outcome;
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
        if (_failedIn is not null)
        {
            throw Breach.Of($"An observed run that failed while {_failedIn} cannot be carried on. It was asked to enter {next}. {Progress()}").ToException();
        }

        if (!next.Follows(_phase))
        {
            throw Breach.Of($"An observed run goes through its stages once, in order. It was asked to enter {next} while {_phase}, which may {_phase.WhatMayFollow()}. {Progress()}").ToException();
        }

        _phase = next;
        _entered.Add(next);
    }

    /// <summary>Says how far the run has got, for messages.</summary>
    /// <returns>"Stages so far: Announcing, Performing." or "No stage has been entered yet.".</returns>
    private string Progress()
    {
        if (_entered.Count == 0)
        {
            return "No stage has been entered yet.";
        }

        var progress = $"Stages so far: {string.Join(", ", _entered)}.";
        if (_failure is not null)
        {
            progress += $" The first failure was a {_failure}.";
        }

        return _outcome is null ? progress : $"{progress} The application ended with {_outcome.Describe()}.";
    }
}
