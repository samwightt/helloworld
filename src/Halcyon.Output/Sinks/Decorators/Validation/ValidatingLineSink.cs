using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Output.Sinks.Decorators.Validation;

/// <summary>
/// The shared shape of the sinks that vet a line before passing it on (Template Method): the subclass
/// decides what makes a line acceptable, and this class numbers the lines it is given, passes the good
/// ones on, and turns a refusal into a <see cref="LineRejectedException"/> that says which sink refused,
/// which line it was, and whether it had refused before. Without it each vetting sink would repeat the
/// same counting and wrapping, or, as they did, refuse with a bare argument failure that could not tell
/// a first mistake from the hundredth.
/// </summary>
internal abstract class ValidatingLineSink : LineSinkDecorator
{
    /// <summary>Numbers the lines judged and the lines refused.</summary>
    private readonly RequestLedger _lines = new();

    /// <summary>Creates the sink.</summary>
    /// <param name="inner">The sink that receives each acceptable line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected ValidatingLineSink(ILineSink inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="LineRejectedException">The line is not acceptable; nothing is passed on.</exception>
    protected sealed override void Write(string line)
    {
        var sequence = _lines.Begin();
        try
        {
            Validate(line);
        }
        catch (ArgumentException refusal)
        {
            throw LineRejectedException.By(this, line, refusal, _lines.Failed(sequence));
        }

        Inner.WriteLine(line);
    }

    /// <summary>Checks one line.</summary>
    /// <param name="line">The line, never <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">The line is not acceptable; the message says why.</exception>
    protected abstract void Validate(string line);
}
