using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Sinks.Decorators;

/// <summary>
/// Template Method base for decorators of an <see cref="ILineSink"/>. Holds the wrapped sink
/// and validates every line before handing it on, so concrete decorators implement only
/// <see cref="Write"/> (what they add around <see cref="Inner"/>) and cannot forget the check.
/// </summary>
internal abstract class LineSinkDecorator : Decorator<ILineSink>, ILineSink
{
    /// <summary>Wraps a sink.</summary>
    /// <param name="inner">The sink being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected LineSinkDecorator(ILineSink inner) : base(inner)
    {
    }

    /// <summary>Validates the line, then lets the decorator write it.</summary>
    /// <param name="line">The line to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    public void WriteLine(string line)
    {
        if (line is null)
        {
            throw new ArgumentNullException(nameof(line), $"{TypeNames.Of(this)} was asked to write a missing line.");
        }

        Write(line);
    }

    /// <summary>Writes an already validated line, adding the decorator's behaviour around <see cref="Inner"/>.</summary>
    /// <param name="line">The line to write; never <see langword="null"/>.</param>
    protected abstract void Write(string line);
}
