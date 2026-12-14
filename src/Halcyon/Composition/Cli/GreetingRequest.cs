using Halcyon.Domain;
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

    /// <summary>The number the first line of each round gets when lines are numbered (1 by default).</summary>
    public int NumberFrom { get; init; } = 1;

    /// <summary>The gap between the numbers of neighbouring lines when lines are numbered (1 by default).</summary>
    public int NumberStep { get; init; } = 1;

    /// <summary>The digits each number is padded to with leading zeros when lines are numbered (1, meaning no padding, by default).</summary>
    public int NumberWidth { get; init; } = 1;

    /// <summary>After how many lines of a round the numbering starts over at <see cref="NumberFrom"/> (0, meaning never, by default).</summary>
    public int NumberRestart { get; init; }

    /// <summary>Whether the lines are numbered from the last to the first, so the first line of a round carries the highest number.</summary>
    public bool NumberDown { get; init; }

    /// <summary>The most lines <c>--number-restart</c> may count before starting over.</summary>
    public const int MostNumberRestart = 1000;

    /// <summary>The widest padding <c>--number-width</c> may ask for.</summary>
    public const int MostNumberWidth = 6;

    /// <summary>The largest gap <c>--number-step</c> may give.</summary>
    public const int MostNumberStep = 100;

    /// <summary>The largest number <c>--number-from</c> may start at.</summary>
    public const int MostNumberFrom = 1000;

    /// <summary>Whether the greetings that go to the screen are written to the standard error stream instead of the standard output.</summary>
    public bool ToStandardError { get; init; }

    /// <summary>A line written once before the first greeting, or <see langword="null"/> for none.</summary>
    public string? Header { get; init; }

    /// <summary>A line written once after the last greeting of a successful run, or <see langword="null"/> for none.</summary>
    public string? Footer { get; init; }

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
    /// its number in front of its line (when lines are numbered), counting from <see cref="NumberFrom"/> in steps of <see cref="NumberStep"/> within a round.
    /// </summary>
    /// <returns>The single-greeting requests, in print order.</returns>
    public IReadOnlyList<GreetingRequest> Singles() =>
        Greetings
            .Select((greeting, index) => new GreetingRequest(greeting, Presentation.WithLeadingText(Numbering.Prefix(NumberFrom + PositionOf(index) * NumberStep, NumberWidth)), 1, Target, LineNumbering.None, DryRun))
            .ToArray();

    /// <summary>Works out how many steps from <see cref="NumberFrom"/> a line's number is.</summary>
    /// <param name="index">The line's place in the round, from 0.</param>
    /// <returns>The place within its block of lines (the whole round, or <see cref="NumberRestart"/> lines), counted from the end instead when <see cref="NumberDown"/> is set.</returns>
    private int PositionOf(int index)
    {
        var blockSize = NumberRestart == 0 ? Greetings.Count : NumberRestart;
        var position = index % blockSize;
        if (!NumberDown)
        {
            return position;
        }

        var blockStart = index - position;
        var length = Math.Min(blockSize, Greetings.Count - blockStart);
        return length - 1 - position;
    }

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
        && NumberFrom == other.NumberFrom
        && NumberStep == other.NumberStep
        && NumberWidth == other.NumberWidth
        && NumberRestart == other.NumberRestart
        && NumberDown == other.NumberDown
        && ToStandardError == other.ToStandardError
        && Header == other.Header
        && Footer == other.Footer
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
        hash.Add(NumberFrom);
        hash.Add(NumberStep);
        hash.Add(NumberWidth);
        hash.Add(NumberRestart);
        hash.Add(NumberDown);
        hash.Add(ToStandardError);
        hash.Add(Header);
        hash.Add(Footer);
        foreach (var greeting in Greetings)
        {
            hash.Add(greeting);
        }

        return hash.ToHashCode();
    }
}
