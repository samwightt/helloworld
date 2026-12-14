using Halcyon.Domain.Addressing;
using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>
/// The registry behind <c>--list &lt;topic&gt;</c>: which topics exist and what each one lists. Each choice table
/// already knows its own names, so this class only wires them to topic names; keeping the wiring out of
/// <see cref="CommandLine"/> leaves that class to parse arguments, and gives the topic catalogue one place to grow.
/// </summary>
internal sealed class ListingTopics
{
    private readonly NamedTable<IReadOnlyList<string>> _topics;

    /// <summary>Builds the catalogue.</summary>
    /// <param name="options">Every option the command line understands (the <c>options</c> topic).</param>
    /// <param name="perPersonOptions">The options that treat particular people differently (the <c>per-person</c> topic).</param>
    /// <exception cref="ArgumentNullException">Either list is <see langword="null"/>.</exception>
    public ListingTopics(IReadOnlyList<string> options, IReadOnlyList<string> perPersonOptions)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(perPersonOptions);

        _topics = new NamedTable<IReadOnlyList<string>>(
            ("styles", GreetingStyles.Names),
            ("cases", GreetingCases.Names),
            ("languages", Languages.Names),
            ("times", DayParts.Names),
            ("days", Weekdays.Names),
            ("groups", GreetingGroupings.Names),
            ("orders", GreetingOrders.Names),
            ("alignments", GreetingAlignments.Names),
            ("output-modes", GreetingOutputModes.Names),
            ("numberings", GreetingNumberings.Names),
            ("formats", GreetingFormats.Names),
            ("options", options),
            ("timestamps", GreetingTimestamps.Names),
            ("variables", EnvironmentDefaults.Variables),
            ("placeholders", [TemplateGreetingFormatter.SalutationPlaceholder, TemplateGreetingFormatter.NamePlaceholder]),
            ("modifiers", GreetingCases.Names),
            ("codes", Languages.CodeLines),
            ("round-orders", GreetingRoundOrders.Names),
            ("per-person", perPersonOptions));
    }

    /// <summary>The topic names, in the order they are offered.</summary>
    public IReadOnlyList<string> Names => _topics.Names;

    /// <summary>Looks a topic up by name, ignoring case.</summary>
    /// <param name="topic">The topic the user typed.</param>
    /// <param name="items">What the topic lists.</param>
    /// <returns><see langword="true"/> when there is such a topic.</returns>
    public bool TryFind(string topic, out IReadOnlyList<string> items) => _topics.TryFind(topic, out items!);
}
