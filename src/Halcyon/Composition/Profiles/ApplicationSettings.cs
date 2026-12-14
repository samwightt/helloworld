using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition.Support;
using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Domain.Sources;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// The choices that describe an application to build: which terminal it uses, which greeting it
/// delivers and whether failures are reported. A parameter object (an immutable record) so the
/// builder carries one validated value instead of a growing list of loose fields, and so a
/// change to one choice is a non-destructive copy.
/// </summary>
internal sealed record ApplicationSettings
{
    /// <summary>Creates settings from an already-built delivery and a failure handling.</summary>
    /// <param name="delivery">What is delivered and where.</param>
    /// <param name="failureHandling">What happens when the application fails.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ApplicationSettings(GreetingDelivery delivery, FailureHandling failureHandling)
    {
        Delivery = Require.NotNull(delivery, typeof(ApplicationSettings));
        FailureHandling = Require.NotNull(failureHandling, typeof(ApplicationSettings));
    }

    /// <summary>What is delivered and where.</summary>
    private GreetingDelivery Delivery { get; }

    /// <summary>Where output and failure reports go.</summary>
    public Terminal Terminal => Delivery.Terminal;

    /// <summary>Supplies the greeting to deliver.</summary>
    public IGreetingSource Source => Delivery.Source;

    /// <summary>What happens when the application fails.</summary>
    public FailureHandling FailureHandling { get; }

    /// <summary>The defaults for a terminal: the domain's default greeting, failures propagating.</summary>
    /// <param name="terminal">Where output and failure reports go.</param>
    /// <returns>Default settings over <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static ApplicationSettings For(Terminal terminal) => new(GreetingDelivery.Default(terminal), FailureHandling.Propagate);

    /// <summary>Copies the settings with a different greeting source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>New settings; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public ApplicationSettings WithSource(IGreetingSource source) => WithDelivery(Delivery.WithSource(source));

    /// <summary>Copies the settings with a different delivery (what is delivered, and where).</summary>
    /// <param name="delivery">The delivery to use.</param>
    /// <returns>New settings with the same failure handling; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="delivery"/> is <see langword="null"/>.</exception>
    public ApplicationSettings WithDelivery(GreetingDelivery delivery) => new(delivery, FailureHandling);

    /// <summary>Copies the settings with a different layout for the delivered greeting.</summary>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <returns>New settings; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public ApplicationSettings WithLayout(IGreetingFormatter layout) => WithDelivery(Delivery.WithLayout(layout));

    /// <summary>Copies the settings with a different way of handling failures.</summary>
    /// <param name="failureHandling">What happens when the application fails.</param>
    /// <returns>New settings; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failureHandling"/> is <see langword="null"/>.</exception>
    public ApplicationSettings WithFailureHandling(FailureHandling failureHandling) => new(Delivery, failureHandling);

    /// <summary>
    /// Creates the factory for the core greeting application these settings describe: the chosen
    /// source, delivered by the chosen terminal's greeting writer, before any decoration.
    /// </summary>
    /// <returns>An undecorated greeting application factory.</returns>
    /// <summary>Names the choices that differ between these settings and earlier ones.</summary>
    /// <param name="earlier">The settings before a step was applied.</param>
    /// <returns>
    /// The aspect names (as <see cref="ChoiceStep{TChoice}.Aspect"/> spells them) of the source, the layout and the
    /// failure handling that are not the same object as before, in that order; none when nothing was changed.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="earlier"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> ChangedFrom(ApplicationSettings earlier)
    {
        if (earlier is null)
        {
            throw new ArgumentNullException(nameof(earlier), "There are no earlier settings to compare these settings with.");
        }

        var changed = new List<string>(3);
        if (!ReferenceEquals(Source, earlier.Source))
        {
            changed.Add(ChoiceStep<IGreetingSource>.Aspect);
        }

        if (!ReferenceEquals(Delivery.Layout, earlier.Delivery.Layout))
        {
            changed.Add(ChoiceStep<IGreetingFormatter>.Aspect);
        }

        if (!ReferenceEquals(FailureHandling, earlier.FailureHandling))
        {
            changed.Add(ChoiceStep<FailureHandling>.Aspect);
        }

        return changed;
    }

    public GreetingApplicationFactory ToGreetingFactory() => Delivery.ToFactory();

    /// <summary>
    /// Assembles the complete factory these settings describe: the core greeting factory with every
    /// requested decorator stage folded over it, innermost first. The settings own this because they
    /// alone know which stages their choices imply.
    /// </summary>
    /// <returns>The decorated factory, or the plain greeting factory when no stage is requested.</returns>
    public IApplicationFactory Assemble() =>
        FailureHandling.Decorate(ToGreetingFactory(), Terminal);

    /// <summary>
    /// Creates a ready-to-run application straight from the settings: assemble the factory, then ask it
    /// for an application. For callers that want the finished application and have no use for the factory.
    /// </summary>
    /// <returns>A new application reflecting every choice in the settings.</returns>
    public IApplication Create() => Assemble().Create();
}
