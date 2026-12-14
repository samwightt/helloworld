using Halcyon.Domain;
using Halcyon.Domain.Addressing;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// Everything the user chose about what to print: the greetings (usually one, several when each
/// named person is greeted on a line of their own), how a line looks, how many times the whole set
/// is printed, where it goes and whether the lines are numbered. One value to hand from the command
/// line to the host. The choices that always travel together are grouped into
/// <see cref="LinePresentation"/> and <see cref="OutputTarget"/>, so a new option extends one of
/// those (or adds one more small value) instead of lengthening this constructor.
/// </summary>
internal sealed record GreetingRequest
{
    /// <summary>The most times one request may be repeated, so a typo cannot flood the terminal.</summary>
    public const int MostTimes = 100;

    /// <summary>Creates a request.</summary>
    /// <param name="greetings">What is said, in the order it is printed; at least one.</param>
    /// <param name="presentation">How each line looks.</param>
    /// <param name="times">How many times the greetings are printed, from 1 to <see cref="MostTimes"/>.</param>
    /// <param name="target">Where the greetings go; <see langword="null"/> for the screen.</param>
    /// <param name="numbering">How the lines of a round are numbered.</param>
    /// <param name="dryRun">Whether to show what would be printed on the screen instead of sending it to <paramref name="target"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greetings"/> or <paramref name="presentation"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="greetings"/> is empty.</exception>
    public GreetingRequest(IReadOnlyList<Greeting> greetings, LinePresentation presentation, int times = 1, OutputTarget? target = null, LineNumbering numbering = LineNumbering.None, bool dryRun = false)
    {
        if (greetings is null)
        {
            throw new ArgumentNullException(nameof(greetings), "A greeting request needs greetings.");
        }

        if (greetings.Count == 0)
        {
            throw new ArgumentException("A greeting request needs at least one greeting.", nameof(greetings));
        }

        Greetings = greetings;
        Presentation = presentation ?? throw new ArgumentNullException(nameof(presentation), "A greeting request needs a presentation.");
        Times = times;
        Target = target ?? OutputTarget.Screen;
        Numbering = numbering;
        DryRun = dryRun;
    }

    /// <summary>Creates a request for several greetings laid out by a layout alone.</summary>
    /// <param name="greetings">What is said, in the order it is printed; at least one.</param>
    /// <param name="layout">How each greeting is written as a line.</param>
    /// <param name="times">How many times the greetings are printed.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="greetings"/> is empty.</exception>
    public GreetingRequest(IReadOnlyList<Greeting> greetings, GreetingLayout layout, int times = 1)
        : this(greetings, new LinePresentation(layout), times)
    {
    }

    /// <summary>Creates a request for one greeting.</summary>
    /// <param name="greeting">What is said.</param>
    /// <param name="presentation">How the line looks.</param>
    /// <param name="times">How many times it is printed.</param>
    /// <param name="target">Where it goes; <see langword="null"/> for the screen.</param>
    /// <param name="numbering">How lines are numbered.</param>
    /// <param name="dryRun">Whether this is a dry run.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> or <paramref name="presentation"/> is <see langword="null"/>.</exception>
    public GreetingRequest(Greeting greeting, LinePresentation presentation, int times = 1, OutputTarget? target = null, LineNumbering numbering = LineNumbering.None, bool dryRun = false)
        : this([greeting ?? throw new ArgumentNullException(nameof(greeting), "A greeting request needs a greeting.")], presentation, times, target, numbering, dryRun)
    {
    }

    /// <summary>Creates a request for one greeting laid out by a layout alone.</summary>
    /// <param name="greeting">What is said.</param>
    /// <param name="layout">How it is written as a line.</param>
    /// <param name="times">How many times it is printed.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingRequest(Greeting greeting, GreetingLayout layout, int times = 1)
        : this(greeting, new LinePresentation(layout), times)
    {
    }

    /// <summary>What the application prints when nothing is asked for: "Hello, World!" once.</summary>
    public static GreetingRequest Default { get; } = new(Greeting.HelloWorld, GreetingLayout.Classic);

    /// <summary>What is said, in the order it is printed.</summary>
    public IReadOnlyList<Greeting> Greetings { get; }

    /// <summary>The first greeting; the only one unless each person is greeted separately.</summary>
    public Greeting Greeting => Greetings[0];

    /// <summary>How each line looks.</summary>
    public LinePresentation Presentation { get; }

    /// <summary>Where the greetings go.</summary>
    public OutputTarget Target { get; }

    /// <summary>How many times the greetings are printed.</summary>
    public int Times { get; }

    /// <summary>How the lines of a round are numbered.</summary>
    public LineNumbering Numbering { get; }

    /// <summary>Whether this is a dry run: the lines are shown on the screen and nothing is written to a file.</summary>
    public bool DryRun { get; }

    /// <summary>How the numbers of numbered lines run: where they start, their spacing and width, and when they start over or count down.</summary>
    public NumberSequence Numbers { get; init; } = NumberSequence.Plain;

    /// <summary>Whether the greetings that go to the screen are written to the standard error stream instead of the standard output.</summary>
    public bool ToStandardError { get; init; }

    /// <summary>A line written once before the first greeting, or <see langword="null"/> for none.</summary>
    public string? Header { get; init; }

    /// <summary>A line written once after the last greeting of a successful run, or <see langword="null"/> for none.</summary>
    public string? Footer { get; init; }

    /// <summary>The line written before each round of greetings, one per round, or none when <c>--round-header</c> was not given.</summary>
    public IReadOnlyList<string> RoundHeaders { get; init; } = [];

    /// <summary>How the order of the people greeted changes from one round to the next (not at all by default).</summary>
    public RoundOrder RoundOrder { get; init; }

    /// <summary>The line written between one round and the next, one per round (the entry of round n is written just before round n), or none when <c>--round-divider</c> was not given.</summary>
    public IReadOnlyList<string> RoundDividers { get; init; } = [];

    /// <summary>The line written after each round of greetings, one per round, or none when <c>--round-footer</c> was not given.</summary>
    public IReadOnlyList<string> RoundFooters { get; init; } = [];

    /// <summary>The most blank lines <c>--round-gap</c> may ask for between rounds.</summary>
    public const int MostRoundGap = 10;

    /// <summary>How many blank lines separate one round of greetings from the next (none by default); only matters when <see cref="Times"/> is more than 1.</summary>
    public int RoundGap { get; init; }

    /// <summary>Whether to report, once the lines are printed, how many were.</summary>
    public bool Summary { get; init; }

    /// <summary>Whether to only check that the command line is valid, printing and writing nothing.</summary>
    public bool Check { get; init; }

    /// <summary>How many lines a successful run prints: one per greeting, for every round.</summary>
    public int LineCount => Greetings.Count * Times;

    /// <summary>Where the lines actually go: the screen for a dry run, otherwise <see cref="Target"/>.</summary>
    public OutputTarget Destination => DryRun ? OutputTarget.Screen : Target;

    /// <summary>The punctuation of each line.</summary>
    public GreetingLayout Layout => Presentation.Layout;

    /// <summary>What goes around each line.</summary>
    public LineFrame Frame => Presentation.Frame;

    /// <summary>Where each line sits within a width.</summary>
    public LineAlignment Alignment => Presentation.Alignment;

    /// <summary>The file the greetings are written to, or <see langword="null"/> for the standard output.</summary>
    public string? OutputPath => Target.Path;

    /// <summary>Whether the file is added to instead of replaced.</summary>
    public bool AppendOutput => Target.Append;

    /// <summary>The formatter the application writes lines with: the layout, framed, then placed.</summary>
    public IGreetingFormatter Formatter => Presentation.Formatter;

    /// <summary>
    /// Splits the request into one request per greeting, each printed once, in order. Each carries
    /// its number in front of its line (when lines are numbered), following <see cref="Numbers"/> within a round.
    /// </summary>
    /// <returns>The single-greeting requests, in print order.</returns>
    public IReadOnlyList<GreetingRequest> Singles() => SinglesOf(Greetings);

    /// <summary>
    /// Splits the request into the single-greeting requests of every round, in print order. When the order of
    /// the names does not change between rounds every round is the same list (the very same instance), so the
    /// caller can build what it needs once; otherwise each round has its own list, numbered by place in that round.
    /// </summary>
    /// <returns>One list of single-greeting requests for each of the <see cref="Times"/> rounds.</returns>
    public IReadOnlyList<IReadOnlyList<GreetingRequest>> SinglesByRound()
    {
        if (RoundOrder == RoundOrder.Same)
        {
            var singles = Singles();
            return Enumerable.Repeat(singles, Times).ToArray();
        }

        return Enumerable.Range(0, Times).Select(round => SinglesOf(RoundOrders.Apply(RoundOrder, Greetings, round))).ToArray();
    }

    /// <summary>Builds the single-greeting requests for some greetings, numbering them by place.</summary>
    private IReadOnlyList<GreetingRequest> SinglesOf(IReadOnlyList<Greeting> greetings) =>
        greetings
            .Select((greeting, index) => new GreetingRequest(greeting, Presentation.WithLeadingText(Numbers.Prefix(Numbering, index, greetings.Count)), 1, Target, LineNumbering.None, DryRun))
            .ToArray();

    /// <summary>Answers whether another request says the same greetings in the same order, presented, numbered, repeated and sent the same way.</summary>
    /// <param name="other">The request to compare with.</param>
    /// <returns><see langword="true"/> when everything matches.</returns>
    public bool Equals(GreetingRequest? other) =>
        other is not null
        && Times == other.Times
        && Numbering == other.Numbering
        && DryRun == other.DryRun
        && Summary == other.Summary
        && Check == other.Check
        && RoundGap == other.RoundGap
        && Numbers == other.Numbers
        && RoundOrder == other.RoundOrder
        && ToStandardError == other.ToStandardError
        && Header == other.Header
        && Footer == other.Footer
        && RoundHeaders.SequenceEqual(other.RoundHeaders)
        && RoundFooters.SequenceEqual(other.RoundFooters)
        && RoundDividers.SequenceEqual(other.RoundDividers)
        && Presentation.Equals(other.Presentation)
        && Target.Equals(other.Target)
        && Greetings.SequenceEqual(other.Greetings);

    /// <summary>Hashes the greetings, presentation, target, count and numbering, consistent with <see cref="Equals(GreetingRequest?)"/>.</summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Presentation);
        hash.Add(Target);
        hash.Add(Times);
        hash.Add(Numbering);
        hash.Add(DryRun);
        hash.Add(Summary);
        hash.Add(Check);
        hash.Add(RoundGap);
        hash.Add(Numbers);
        hash.Add(RoundOrder);
        hash.Add(ToStandardError);
        hash.Add(Header);
        hash.Add(Footer);
        hash.Add(RoundHeaders.Count);
        hash.Add(RoundFooters.Count);
        hash.Add(RoundDividers.Count);
        foreach (var greeting in Greetings)
        {
            hash.Add(greeting);
        }

        return hash.ToHashCode();
    }
}
