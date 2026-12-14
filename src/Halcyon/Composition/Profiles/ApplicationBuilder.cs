using Halcyon.Domain.Patterns;
using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition.Support;
using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Domain.Sources;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// A fluent, immutable builder for the application's <see cref="IApplicationFactory"/>: pick the
/// terminal, the greeting to deliver and whether failures are reported, then <see cref="Build"/>.
/// Each step returns a new builder, so a partly configured builder can be shared safely and the
/// order in which the decorator stack is assembled lives in one place rather than in each caller.
/// </summary>
internal sealed class ApplicationBuilder
{
    /// <summary>The choices made so far.</summary>
    /// <summary>The breach of a profile step that returns no builder.</summary>
    private static readonly Breach StepProducedNothing = Breach.Of("A profile step configured no builder.");

    /// <summary>The breach of a profile step that returns a builder missing choices made before it.</summary>
    private static readonly Breach StepForgot = Breach.Of("A profile step must keep the choices already made.");

    /// <summary>The breach of a step that changes an aspect it does not declare.</summary>
    private static readonly Breach StepStrayed = Breach.Of("A profile step may change only the aspects it declares.");

    private readonly ApplicationSettings _settings;

    /// <summary>The aspects profile steps have decided on this builder so far; a later step may not decide one again.</summary>
    private readonly DecidedAspects _decided;

    /// <summary>The aspects profile steps have decided on this builder so far.</summary>
    public DecidedAspects Decided => _decided;

    /// <summary>Creates a builder over the given settings.</summary>
    /// <param name="settings">The choices the built application reflects.</param>
    /// <param name="decided">The aspects profile steps have already decided.</param>
    private ApplicationBuilder(ApplicationSettings settings, DecidedAspects decided)
    {
        _settings = settings;
        _decided = decided;
    }

    /// <summary>Starts a builder for a terminal: the default greeting, failures not yet reported.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <returns>A builder with default settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static ApplicationBuilder On(Terminal terminal) => new(ApplicationSettings.For(terminal), DecidedAspects.None);

    /// <summary>Chooses the greeting the application delivers.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <returns>A new builder with the given source.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Delivering(IGreetingSource source) => new(_settings.WithSource(source), _decided);

    /// <summary>Chooses how the delivered greeting is laid out.</summary>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <returns>A new builder with the given layout.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder LayingOut(IGreetingFormatter layout) => new(_settings.WithLayout(layout), _decided);

    /// <summary>Chooses what happens when the application fails.</summary>
    /// <param name="failureHandling">The failure handling strategy to use.</param>
    /// <returns>A new builder with the given failure handling.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failureHandling"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder HandlingFailures(FailureHandling failureHandling) => new(_settings.WithFailureHandling(failureHandling), _decided);

    /// <summary>Assembles the factory from the chosen settings.</summary>
    /// <returns>A factory for the configured application, wrapped in failure handling if requested.</returns>
    public IApplicationFactory Build() => _settings.Assemble();

    /// <summary>
    /// Assembles the factory and immediately asks it for an application, for callers that only
    /// ever want the finished application and never the factory itself.
    /// </summary>
    /// <returns>A new application built from the chosen settings.</returns>
    public IApplication Create() => _settings.Create();

    /// <summary>Applies a profile step to this builder, so steps chain like any other fluent choice.</summary>
    /// <param name="step">The step whose choice is made.</param>
    /// <returns>A new builder with the step's choice made; this builder is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="step"/> decides an aspect an earlier step already decided on this builder.</exception>
    public ApplicationBuilder Then(IProfileStep step)
    {
        _decided.Admit(step);
        var configured = StepProducedNothing.About(step).Unless(step.Apply(this));
        KeptEarlierChoices(configured, step);
        ChangedOnlyItsOwnAspects(configured, step);
        return new(configured._settings, configured._decided.Including(step));
    }

    /// <summary>
    /// Presents this configured builder as an <see cref="IApplicationFactory"/>, so it can be handed
    /// to code that only knows the factory seam. Each application is still created on demand.
    /// </summary>
    /// <returns>A factory that creates applications from this builder's current choices.</returns>
    /// <summary>Checks that a step's result still holds every choice this builder had made before the step ran.</summary>
    /// <param name="configured">The builder the step returned.</param>
    /// <param name="step">The step that ran, named in the failure.</param>
    /// <exception cref="InvalidOperationException">The step returned a builder that lacks an earlier choice; the message names each one.</exception>
    private void KeptEarlierChoices(ApplicationBuilder configured, IProfileStep step)
    {
        var forgotten = new Offenders();
        forgotten.AddEach(configured._decided.Lacking(_decided.Names), static aspect => aspect);
        forgotten.Report(() => StepForgot.About(step), "Forgotten", () => $"Before the step the builder had decided: {_decided.Describe()}.");
    }

    /// <summary>Checks that a step changed only the aspects it declares, so what a step decides is what it says it decides.</summary>
    /// <param name="configured">The builder the step returned.</param>
    /// <param name="step">The step that was applied to this builder.</param>
    /// <exception cref="InvalidOperationException">The step changed an aspect that is not among its <see cref="IProfileStep.Aspects"/>.</exception>
    private void ChangedOnlyItsOwnAspects(ApplicationBuilder configured, IProfileStep step)
    {
        var strayed = new Offenders();
        strayed.AddEach(configured._settings.ChangedFrom(_settings).Where(aspect => !step.Aspects.Contains(aspect)), static aspect => aspect);
        strayed.Report(() => StepStrayed.About(step), "Changed without declaring", () => $"The step declares: {string.Join(", ", step.Aspects)}.");
    }

    public IApplicationFactory AsFactory() => new BuilderApplicationFactory(this);
}
