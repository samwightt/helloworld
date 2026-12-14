using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Failures;

/// <summary>
/// Base of the failures that say what the output package was doing when something beneath failed: opening a
/// terminal, making a sink or a writer, formatting, writing a greeting. Each such step catches what the
/// layers beneath it throw and re-throws it as its own kind of <see cref="OutputFailure"/> with the original
/// as the cause; this base is the one place that decides what is worth dressing up, so the steps agree.
/// </summary>
internal abstract class OutputFailure : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="message">Says what the step was doing.</param>
    /// <param name="cause">What the layers beneath threw.</param>
    /// <exception cref="ArgumentNullException"><paramref name="cause"/> is <see langword="null"/>.</exception>
    protected OutputFailure(string message, Exception cause) : base(message, Argument.NotNull(cause, typeof(OutputFailure)))
    {
        Steps = 1 + (cause is OutputFailure deeper ? deeper.Steps : 0);
    }

    /// <summary>
    /// The message of the step, and for a step that dressed another step's failure, where in the chain it is, so
    /// a report that shows only the outermost message still says how deep the failure came from.
    /// </summary>
    public override string Message => InnerException is OutputFailure deeper
        ? $"{base.Message} (step {Steps} of the output set-up, inside {deeper.Doing})"
        : base.Message;

    /// <summary>What this step does, in a few words, for the chain a nested failure reports.</summary>
    protected abstract string Doing { get; }

    /// <summary>The most steps one failure may pass through; past this a step is wrapping in a cycle and says no more.</summary>
    public const int MostSteps = 6;

    /// <summary>How many steps of the output package the failure passed through: one for itself plus each nested one.</summary>
    public int Steps { get; }

    /// <summary>Decides whether a step dresses a failure from beneath in its own kind of failure.</summary>
    /// <typeparam name="TStep">The kind of failure the step throws.</typeparam>
    /// <param name="failure">What the layers beneath threw.</param>
    /// <returns>
    /// <see langword="false"/> for a failure the step already dressed (it would say the same twice), a fatal
    /// failure, or a cancellation (a request to stop, not a fault in what was being done), or one that has already passed
    /// through <see cref="MostSteps"/> steps (so a cycle of steps wrapping each other ends); <see langword="true"/> otherwise.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses<TStep>(Exception failure) where TStep : OutputFailure =>
        Argument.NotNull(failure, typeof(OutputFailure)) is not TStep
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure)
        && (failure is not OutputFailure passed || passed.Steps < MostSteps);
}
