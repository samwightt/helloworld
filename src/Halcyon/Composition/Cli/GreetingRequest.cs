using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// Everything the user chose about what to print: the greetings (usually one, several when each
/// named person is greeted on a line of their own), how each is laid out, and how many times the
/// whole set is printed. One value to hand from the command line to the host, so each new option
/// extends this record instead of adding another parameter to every method on the way.
/// </summary>
internal sealed record GreetingRequest
{
    /// <summary>The most times one request may be repeated, so a typo cannot flood the terminal.</summary>
    public const int MostTimes = 100;

    /// <summary>Creates a request for several greetings, printed in order.</summary>
    /// <param name="greetings">What is said, in the order it is printed; at least one.</param>
    /// <param name="layout">How each greeting is written as a line.</param>
    /// <param name="times">How many times the greetings are printed, from 1 to <see cref="MostTimes"/>.</param>
    /// <param name="alignment">Where each line sits; <see langword="null"/> for <see cref="LineAlignment.None"/>.</param>
    /// <param name="outputPath">The file to write the greetings to; <see langword="null"/> for the standard output.</param>
    /// <param name="appendOutput">Whether to add to the file instead of replacing it; meaningless without a path.</param>
    /// <param name="frame">What goes around each line; <see langword="null"/> for <see cref="LineFrame.None"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greetings"/> or <paramref name="layout"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="greetings"/> is empty.</exception>
    public GreetingRequest(IReadOnlyList<Greeting> greetings, GreetingLayout layout, int times = 1, LineAlignment? alignment = null, string? outputPath = null, bool appendOutput = false, LineFrame? frame = null)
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
        Layout = layout ?? throw new ArgumentNullException(nameof(layout), "A greeting request needs a layout.");
        Times = times;
        Alignment = alignment ?? LineAlignment.None;
        OutputPath = outputPath;
        AppendOutput = appendOutput;
        Frame = frame ?? LineFrame.None;
    }

    /// <summary>Creates a request for one greeting.</summary>
    /// <param name="greeting">What is said.</param>
    /// <param name="layout">How it is written as a line.</param>
    /// <param name="times">How many times it is printed, from 1 to <see cref="MostTimes"/>.</param>
    /// <param name="alignment">Where the line sits; <see langword="null"/> for <see cref="LineAlignment.None"/>.</param>
    /// <param name="outputPath">The file to write to; <see langword="null"/> for the standard output.</param>
    /// <param name="appendOutput">Whether to add to the file instead of replacing it.</param>
    /// <param name="frame">What goes around the line; <see langword="null"/> for <see cref="LineFrame.None"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> or <paramref name="layout"/> is <see langword="null"/>.</exception>
    public GreetingRequest(Greeting greeting, GreetingLayout layout, int times = 1, LineAlignment? alignment = null, string? outputPath = null, bool appendOutput = false, LineFrame? frame = null)
        : this([greeting ?? throw new ArgumentNullException(nameof(greeting), "A greeting request needs a greeting.")], layout, times, alignment, outputPath, appendOutput, frame)
    {
    }

    /// <summary>What the application prints when nothing is asked for: "Hello, World!" once.</summary>
    public static GreetingRequest Default { get; } = new(Greeting.HelloWorld, GreetingLayout.Classic);

    /// <summary>What is said, in the order it is printed.</summary>
    public IReadOnlyList<Greeting> Greetings { get; }

    /// <summary>The first greeting; the only one unless each person is greeted separately.</summary>
    public Greeting Greeting => Greetings[0];

    /// <summary>How each greeting is written as a line.</summary>
    public GreetingLayout Layout { get; }

    /// <summary>Where each line sits within a width.</summary>
    public LineAlignment Alignment { get; }

    /// <summary>The file the greetings are written to, or <see langword="null"/> for the standard output.</summary>
    public string? OutputPath { get; }

    /// <summary>What goes around each line, inside any alignment.</summary>
    public LineFrame Frame { get; }

    /// <summary>Whether the file is added to instead of replaced.</summary>
    public bool AppendOutput { get; }

    /// <summary>The formatter the application writes lines with: the layout, framed, then placed by the alignment.</summary>
    public IGreetingFormatter Formatter => Alignment.Apply(Frame.Apply(Layout));

    /// <summary>How many times the greetings are printed.</summary>
    public int Times { get; }

    /// <summary>Splits the request into one request per greeting, each printed once, in order.</summary>
    /// <returns>The single-greeting requests, in print order.</returns>
    public IReadOnlyList<GreetingRequest> Singles() =>
        Greetings.Select(greeting => new GreetingRequest(greeting, Layout, 1, Alignment, OutputPath, AppendOutput, Frame)).ToArray();

    /// <summary>Answers whether another request says the same greetings in the same order, laid out and repeated the same way.</summary>
    /// <param name="other">The request to compare with.</param>
    /// <returns><see langword="true"/> when everything matches.</returns>
    public bool Equals(GreetingRequest? other) =>
        other is not null && Layout.Equals(other.Layout) && Times == other.Times && Alignment.Equals(other.Alignment) && OutputPath == other.OutputPath && AppendOutput == other.AppendOutput && Frame.Equals(other.Frame) && Greetings.SequenceEqual(other.Greetings);

    /// <summary>Hashes the greetings, layout and count, consistent with <see cref="Equals(GreetingRequest?)"/>.</summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Layout);
        hash.Add(Times);
        hash.Add(Alignment);
        hash.Add(OutputPath);
        hash.Add(AppendOutput);
        hash.Add(Frame);
        foreach (var greeting in Greetings)
        {
            hash.Add(greeting);
        }

        return hash.ToHashCode();
    }
}
