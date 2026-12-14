using Halcyon.Domain.Construction;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// The choices made so far toward a greeting writer (where lines go and how greetings are laid
/// out, either possibly still unchosen), as an immutable value of its own. The builder used to
/// hold the two choices and also write out the failure for each missing one; here each missing
/// choice is reported through a <see cref="Breach"/> declared next to the choice it concerns, using
/// <see cref="Chosen{T}.ValueOr"/>, and the builder is left as the vocabulary for filling the
/// choices in.
/// </summary>
internal sealed class WriterChoices
{
    /// <summary>The breach of building a writer with nowhere to write.</summary>
    private static readonly Breach NoOutput = Breach.Of("A greeting writer needs an output.");

    /// <summary>The breach of building a writer with no layout.</summary>
    private static readonly Breach NoLayout = Breach.Of("A greeting writer needs a layout.");

    /// <summary>Where each greeting line is written, once chosen.</summary>
    private readonly Chosen<ILineSink> _output;

    /// <summary>How each greeting is laid out, once chosen.</summary>
    private readonly Chosen<IGreetingFormatter> _formatter;

    /// <summary>Creates choices from the two parts.</summary>
    /// <param name="output">Where lines are written, if chosen.</param>
    /// <param name="formatter">How greetings are laid out, if chosen.</param>
    private WriterChoices(Chosen<ILineSink> output, Chosen<IGreetingFormatter> formatter)
    {
        _output = output;
        _formatter = formatter;
    }

    /// <summary>Choices with nothing chosen yet.</summary>
    public static WriterChoices None { get; } = new(Chosen<ILineSink>.Nothing, Chosen<IGreetingFormatter>.Nothing);

    /// <summary>
    /// Makes choices with both parts already chosen, the complete state that the standard writer
    /// wants, without replaying the two steps one by one (as <c>GreetingChoices.Of</c> does for
    /// greetings).
    /// </summary>
    /// <param name="output">The sink each line goes to.</param>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>Choices with both parts chosen.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static WriterChoices Of(ILineSink output, IGreetingFormatter formatter) =>
        new(Chosen<ILineSink>.Of(output), Chosen<IGreetingFormatter>.Of(formatter));

    /// <summary>Records where lines are written.</summary>
    /// <param name="output">The sink each line goes to.</param>
    /// <returns>New choices with the sink set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public WriterChoices WritingTo(ILineSink output) => new(Chosen<ILineSink>.Of(output), _formatter);

    /// <summary>Records how greetings are laid out.</summary>
    /// <param name="formatter">Renders each greeting to its line of text.</param>
    /// <returns>New choices with the layout set; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public WriterChoices LaidOutBy(IGreetingFormatter formatter) => new(_output, Chosen<IGreetingFormatter>.Of(formatter));

    /// <summary>Reads the chosen sink, naming the missing choice if there is none, so each choice is read through the choices' own interface with its own breach.</summary>
    /// <returns>The sink that was chosen.</returns>
    /// <exception cref="InvalidOperationException">No sink has been chosen; the message says a writer needs an output.</exception>
    public ILineSink ChosenOutput() => _output.ValueOr(NoOutput);

    /// <summary>Reads the chosen layout, naming the missing choice if there is none, so each choice is read through the choices' own interface with its own breach.</summary>
    /// <returns>The layout that was chosen.</returns>
    /// <exception cref="InvalidOperationException">No layout has been chosen; the message says a writer needs a layout.</exception>
    public IGreetingFormatter ChosenLayout() => _formatter.ValueOr(NoLayout);

    /// <summary>Makes the text greeting writer the choices describe, the innermost layer of the writer stack.</summary>
    /// <returns>A writer that lays greetings out with the chosen layout and writes them to the chosen sink.</returns>
    /// <exception cref="InvalidOperationException">The sink (checked first) or the layout has not been chosen.</exception>
    public TextGreetingWriter ToTextWriter() => ToComplete().ToTextWriter();

    /// <summary>
    /// Checks both parts were chosen and returns them as <see cref="CompleteWriterChoices"/>, whose
    /// type says both are present.
    /// </summary>
    /// <returns>Complete choices holding the chosen output and layout.</returns>
    /// <exception cref="InvalidOperationException">The output or the layout has not been chosen; when neither has, the message names both.</exception>
    public CompleteWriterChoices ToComplete()
    {
        var missing = Missing();
        if (missing.Count == 2)
        {
            throw Breach.Of(Needs.Of("greeting writer", missing)).ToException();
        }

        return CompleteWriterChoices.Of(ChosenOutput(), ChosenLayout());
    }

    /// <summary>Names every choice still to be made, so a writer missing both reports both at once.</summary>
    /// <returns>"output" and/or "layout", output first; empty when both are chosen.</returns>
    public IReadOnlyList<string> Missing()
    {
        var missing = new List<string>(2);
        if (!_output.IsMade)
        {
            missing.Add("output");
        }

        if (!_formatter.IsMade)
        {
            missing.Add("layout");
        }

        return missing;
    }

    /// <summary>Answers whether both the output and the layout have been chosen.</summary>
    /// <returns><see langword="true"/> if nothing is missing.</returns>
    public bool IsComplete() => Missing().Count == 0;
}
