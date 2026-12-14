using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Composition.Support;
using Halcyon.Application;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Composition.Profiles;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Composition.Factories;

/// <summary>
/// Wires a greeting application from a greeting source and an <see cref="IGreetingWriter"/>.
/// It depends only on those abstractions: how the greeting is rendered and where it goes
/// is decided by the writer it is handed.
/// </summary>
internal sealed class GreetingApplicationFactory : IApplicationFactory
{
    /// <summary>The delivery every created application carries out; built once, since a plan only describes a delivery.</summary>
    private readonly DeliveryPlan _plan;

    /// <summary>Creates a factory for an application with the given greeting source and writer, observed by nobody.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApplicationFactory(IGreetingSource source, IGreetingWriter writer)
        : this(DeliveryPlan.Silently(source, writer))
    {
    }

    /// <summary>Creates a factory for applications that carry out a delivery plan.</summary>
    /// <param name="plan">Where the greeting comes from, where it is written, and who is told.</param>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    private GreetingApplicationFactory(DeliveryPlan plan)
    {
        _plan = Require.NotNull(plan, typeof(GreetingApplicationFactory));
    }

    /// <summary>Creates a factory for applications that carry out a delivery plan, named for what it is given.</summary>
    /// <param name="plan">Where the greeting comes from, where it is written, and who is told.</param>
    /// <returns>A factory whose applications all carry out <paramref name="plan"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public static GreetingApplicationFactory Planned(DeliveryPlan plan) => new(plan);

    /// <summary>
    /// Creates a factory that delivers a source's greeting to a terminal's output in a chosen layout,
    /// so callers hand over "where" (the terminal) and "how it looks" and never assemble the writer themselves.
    /// </summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="terminal">The terminal whose output receives the greeting.</param>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <returns>A factory for applications that greet on <paramref name="terminal"/> in <paramref name="layout"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingApplicationFactory For(IGreetingSource source, Terminal terminal, IGreetingFormatter layout) =>
        new GreetingDelivery(source, terminal, layout).ToFactory();

    /// <inheritdoc />
    public IApplication Create() => GreetingApp.Delivering(_plan);
}
