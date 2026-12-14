using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// How a line looks: its layout (the punctuation), the frame around it and where it is placed. The
/// three always travel together and are applied in one order (layout, then frame, then alignment), so
/// they are one value with one <see cref="Formatter"/> instead of three loose pieces on every request.
/// </summary>
internal sealed record LinePresentation
{
    /// <summary>Creates a presentation from its three parts.</summary>
    /// <param name="layout">The punctuation of the line.</param>
    /// <param name="frame">What goes around the line; <see langword="null"/> for <see cref="LineFrame.None"/>.</param>
    /// <param name="alignment">Where the framed line sits; <see langword="null"/> for <see cref="LineAlignment.None"/>.</param>
    /// <param name="format">What kind of line is written; for <see cref="LineFormat.Json"/> the layout is not used.</param>
    /// <param name="indent">How many spaces go before everything else on each line; none by default.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="indent"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public LinePresentation(GreetingLayout layout, LineFrame? frame = null, LineAlignment? alignment = null, LineFormat format = LineFormat.Text, int indent = 0)
    {
        Format = format;
        Indent = indent < 0 ? throw new ArgumentOutOfRangeException(nameof(indent), indent, "A line cannot be indented by less than nothing.") : indent;
        Layout = layout ?? throw new ArgumentNullException(nameof(layout), "A line presentation needs a layout.");
        Frame = frame ?? LineFrame.None;
        Alignment = alignment ?? LineAlignment.None;
    }

    /// <summary>What kind of line is written.</summary>
    public LineFormat Format { get; }

    /// <summary>How many spaces go before everything else on each line (the number, the prefix, the line, the suffix and any alignment padding).</summary>
    public int Indent { get; }

    /// <summary>The punctuation of the line.</summary>
    public GreetingLayout Layout { get; }

    /// <summary>What goes around the line.</summary>
    public LineFrame Frame { get; }

    /// <summary>Where the framed line sits within a width.</summary>
    public LineAlignment Alignment { get; }

    /// <summary>A template that writes the line itself, in place of the layout; <see langword="null"/> to use the layout.</summary>
    public TemplateGreetingFormatter? Template { get; init; }

    /// <summary>The lines of particular people, or of people in turn, that differ from the usual one; <see cref="PersonalLines.None"/> for none.</summary>
    public PersonalLines Personal { get; init; } = PersonalLines.None;

    /// <summary>The most visible characters a finished line may have; <see langword="null"/> to leave lines whole.</summary>
    public int? Clip { get; init; }

    /// <summary>The formatter that writes a line this way: the layout (or JSON, CSV or XML), framed, placed, indented, then clipped.</summary>
    public IGreetingFormatter Formatter => built ??= Clipped(Indented(Alignment.Apply(Frame.Apply(Personal.Apply(Usual)))));

    /// <summary>The formatter once built, so a rotation in <see cref="Personal"/> keeps its place from one greeting to the next.</summary>
    private IGreetingFormatter? built;

    /// <summary>Puts the clip, if there is one, around a formatter.</summary>
    /// <param name="formatter">The formatter whose lines may be clipped.</param>
    /// <returns>The formatter itself when there is no clip, otherwise one that clips its lines.</returns>
    private IGreetingFormatter Clipped(IGreetingFormatter formatter) =>
        Clip is { } limit ? new ClippedGreetingFormatter(formatter, limit) : formatter;

    /// <summary>Puts the indent, if there is one, around a formatter.</summary>
    /// <param name="formatter">The formatter to indent.</param>
    /// <returns>The formatter itself for no indent, otherwise one that indents its lines.</returns>
    private IGreetingFormatter Indented(IGreetingFormatter formatter) =>
        Indent == 0 ? formatter : new IndentedGreetingFormatter(formatter, Indent);

    /// <summary>The formatter for everyone without a line of their own: a rotation, a template, JSON, CSV, XML, HTML or YAML for those formats, otherwise the layout.</summary>
    private IGreetingFormatter Usual => Personal.Rotation() ?? Template as IGreetingFormatter ?? Format switch
    {
        LineFormat.Json => JsonGreetingFormatter.Instance,
        LineFormat.Csv => CsvGreetingFormatter.Instance,
        LineFormat.Xml => XmlGreetingFormatter.Instance,
        LineFormat.Html => HtmlGreetingFormatter.Instance,
        LineFormat.Yaml => YamlGreetingFormatter.Instance,
        _ => Layout,
    };

    /// <summary>Copies the presentation with text added in front of the frame's prefix.</summary>
    /// <param name="text">What to put before everything the frame already puts before the line, such as a number.</param>
    /// <returns>A new presentation; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public LinePresentation WithLeadingText(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "There is no text to put in front of the line.");
        }

        return text.Length == 0 ? this : new LinePresentation(Layout, new LineFrame(text + Frame.Prefix, Frame.Suffix), Alignment, Format, Indent) { Template = Template, Clip = Clip, Personal = Personal };
    }
}
