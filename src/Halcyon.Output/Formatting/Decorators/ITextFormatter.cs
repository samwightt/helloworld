using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>Renders values of one type as display text.</summary>
/// <typeparam name="T">The type of value rendered.</typeparam>
public interface ITextFormatter<in T>
{
    /// <summary>Renders the value as text.</summary>
    /// <param name="value">The value to render.</param>
    /// <returns>The text representation of <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    string Format(T value);
}
