using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// Writer choices known to be complete (the type-state pattern, as <c>CompleteChoices</c> is for
/// greetings): an output and a layout, both present. <see cref="WriterChoices"/> may lack either,
/// so building a writer meant fetching each part and trusting both were there; once the check has
/// passed, this type carries the proof, and building the writer has nothing left to verify.
/// </summary>
internal sealed class CompleteWriterChoices
{
    /// <summary>Where lines are written.</summary>
    private readonly ILineSink _output;

    /// <summary>How greetings are laid out as text.</summary>
    private readonly IGreetingFormatter _formatter;

    /// <summary>Creates complete choices from the two parts.</summary>
    /// <param name="output">Where lines are written.</param>
    /// <param name="formatter">How greetings are laid out as text.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    private CompleteWriterChoices(ILineSink output, IGreetingFormatter formatter)
    {
        _output = Argument.NotNull(output, typeof(CompleteWriterChoices));
        _formatter = Argument.NotNull(formatter, typeof(CompleteWriterChoices));
    }

    /// <summary>Makes complete choices from two parts that are both present.</summary>
    /// <param name="output">Where lines are written.</param>
    /// <param name="formatter">How greetings are laid out as text.</param>
    /// <returns>Choices holding both parts.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static CompleteWriterChoices Of(ILineSink output, IGreetingFormatter formatter) => new(output, formatter);

    /// <summary>Builds the writer these choices describe.</summary>
    /// <returns>A writer that formats greetings with the layout and writes them to the output.</returns>
    public TextGreetingWriter ToTextWriter() => TextGreetingWriter.To(_output, _formatter);
}
