using Halcyon.Output.Terminals;
namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// The "one for normal output, one for errors" pairing as a type of its own (a value object),
/// whatever the two are: text streams, line sinks, or anything else a process keeps in twos.
/// Holding the pairing, its null checks and the ability to treat both halves the same way in one
/// place stops each class that needs a pair from re-implementing it.
/// </summary>
/// <typeparam name="T">What each half of the pair is.</typeparam>
internal sealed record OutputErrorPair<T>
    where T : class
{
    /// <summary>Creates a pair from its two halves.</summary>
    /// <param name="output">The half for normal output.</param>
    /// <param name="error">The half for error output.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public OutputErrorPair(T output, T error)
    {
        Output = Argument.NotNull(output);
        Error = Argument.NotNull(error);
    }

    /// <summary>
    /// Pairs two halves through a named factory, so code that holds a pair says what it is making
    /// ("the pair of this output and this error") instead of calling the constructor, as the other
    /// output-layer values (<c>Over</c>, <c>From</c>) do.
    /// </summary>
    /// <param name="output">The half for normal output.</param>
    /// <param name="error">The half for error output.</param>
    /// <returns>A pair of <paramref name="output"/> and <paramref name="error"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static OutputErrorPair<T> Of(T output, T error) => new(output, error);

    /// <summary>The half for normal output.</summary>
    public T Output { get; }

    /// <summary>The half for error output.</summary>
    public T Error { get; }

    /// <summary>
    /// Converts both halves the same way, output first, so a change that applies to the pair (making
    /// a sink for each stream, say) is written once and cannot treat the two differently.
    /// </summary>
    /// <typeparam name="TResult">What each half becomes.</typeparam>
    /// <param name="convert">Converts one half.</param>
    /// <returns>A pair of the converted halves, output converted before error.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="convert"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="convert"/> throws propagates; the error half is not converted if the output half fails.</exception>
    public OutputErrorPair<TResult> Map<TResult>(Func<T, TResult> convert)
        where TResult : class
    {
        ArgumentNullException.ThrowIfNull(convert);
        return OutputErrorPair<TResult>.Of(convert(Output), convert(Error));
    }
}
