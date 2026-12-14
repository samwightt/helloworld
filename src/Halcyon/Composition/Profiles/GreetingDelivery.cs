using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Composition.Support;
using Halcyon.Composition.Factories;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// What is delivered and where: a greeting source paired with the terminal that receives it. A
/// parameter object for the two choices that only make sense together (they are all the greeting
/// factory needs), so settings treat "the delivery" as one concept and the factory recipe lives
/// next to the data it uses.
/// </summary>
internal sealed record GreetingDelivery
{
    /// <summary>Creates a delivery of a greeting source to a terminal in the classic layout.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="terminal">The terminal whose output receives the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingDelivery(IGreetingSource source, Terminal terminal) : this(source, terminal, GreetingLayout.Classic)
    {
    }

    /// <summary>Creates a delivery of a greeting source to a terminal in a given layout.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="terminal">The terminal whose output receives the greeting.</param>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingDelivery(IGreetingSource source, Terminal terminal, IGreetingFormatter layout)
    {
        Source = Require.NotNull(source, typeof(GreetingDelivery));
        Terminal = Require.NotNull(terminal, typeof(GreetingDelivery));
        Layout = Require.NotNull(layout, typeof(GreetingDelivery));
    }

    /// <summary>Supplies the greeting to deliver.</summary>
    public IGreetingSource Source { get; }

    /// <summary>The terminal whose output receives the greeting.</summary>
    public Terminal Terminal { get; }

    /// <summary>Renders each greeting to its line of text.</summary>
    public IGreetingFormatter Layout { get; }

    /// <summary>
    /// The default delivery to a terminal: the domain's own default greeting, so callers never name
    /// <see cref="Greeting.HelloWorld"/> just to say "the usual greeting".
    /// </summary>
    /// <param name="terminal">The terminal whose output receives the greeting.</param>
    /// <returns>A delivery of <see cref="Greeting.HelloWorld"/> to <paramref name="terminal"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public static GreetingDelivery Default(Terminal terminal) => new(Greeting.HelloWorld, terminal);

    /// <summary>Copies the delivery with a different greeting source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>A new delivery to the same terminal; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public GreetingDelivery WithSource(IGreetingSource source) => new(source, Terminal, Layout);

    /// <summary>Copies the delivery with a different layout.</summary>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <returns>A new delivery of the same greeting to the same terminal; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public GreetingDelivery WithLayout(IGreetingFormatter layout) => new(Source, Terminal, layout);

    /// <summary>
    /// Describes this delivery as the application layer's plan: the source, the writer the terminal
    /// builds for the layout, and nobody observing. The delivery knows its three choices, so it, not
    /// the factory, decides how they become a plan.
    /// </summary>
    /// <returns>A plan that delivers <see cref="Source"/>'s greeting to <see cref="Terminal"/> in <see cref="Layout"/>.</returns>
    public DeliveryPlan ToPlan() => DeliveryPlan.Silently(Source, Terminal.GreetingWriter(Layout));

    /// <summary>Creates the factory for applications that make this delivery, before any decoration.</summary>
    /// <returns>A greeting application factory for <see cref="Source"/> on <see cref="Terminal"/> in <see cref="Layout"/>.</returns>
    public GreetingApplicationFactory ToFactory() => GreetingApplicationFactory.Planned(ToPlan());
}
