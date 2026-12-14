using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Terminals;
using Halcyon.Domain.Patterns.Diagnostics;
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
        Output = output ?? throw Missing(StreamSide.Output, nameof(output));
        Error = error ?? throw Missing(StreamSide.Error, nameof(error));
    }

    /// <summary>Builds the exception for a half that was not supplied, naming the half and what the pair holds.</summary>
    /// <param name="side">Which half is missing.</param>
    /// <param name="parameter">The constructor parameter that was <see langword="null"/>.</param>
    /// <returns>An <see cref="ArgumentNullException"/> saying which half of a pair of <typeparamref name="T"/> is missing.</returns>
    private static ArgumentNullException Missing(StreamSide side, string parameter) =>
        new(parameter, $"A pair of {TypeNames.Of(typeof(T))} needs its {side.Wording()}, and it was null.");

    /// <summary>Whether both halves are the very same object, as when one stream serves output and errors alike.</summary>
    public bool IsOneObject => ReferenceEquals(Output, Error);

    /// <summary>Says what the pair holds, collapsing it to one description when both halves are one object.</summary>
    /// <returns>For example <c>one StringWriter for output and error</c> or <c>output: A, error: B</c>.</returns>
    public string Describe() =>
        IsOneObject
            ? $"one {TypeNames.Of(Output)} for output and error"
            : $"output: {TypeNames.Of(Output)}, error: {TypeNames.Of(Error)}";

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
    /// <exception cref="InvalidOperationException"><paramref name="convert"/> produced nothing for a half; the message names the half.</exception>
    /// <exception cref="Exception">Whatever <paramref name="convert"/> throws propagates; the error half is not converted if the output half fails.</exception>
    public OutputErrorPair<TResult> Map<TResult>(Func<T, TResult> convert)
        where TResult : class
    {
        if (convert is null)
        {
            throw new ArgumentNullException(nameof(convert), $"A pair of {TypeNames.Of(typeof(T))} cannot be converted without a function to convert each half.");
        }

        return OutputErrorPair<TResult>.Build(side => convert(Half(side)));
    }

    /// <summary>Picks one half of the pair by side.</summary>
    /// <param name="side">Which half to pick.</param>
    /// <returns>The output for <see cref="StreamSide.Output"/>, the error for <see cref="StreamSide.Error"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is not a defined side.</exception>
    public T Half(StreamSide side) => side switch
    {
        StreamSide.Output => Output,
        StreamSide.Error => Error,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, $"A pair has only an output half and an error half, not side {(int)side}."),
    };

    /// <summary>
    /// Makes a pair by making each half from its side, output first, and insists every half is
    /// made: the one way a pair is built from something that depends on which half it is, so the
    /// "nothing was made for this half" failure is written, and worded, once.
    /// </summary>
    /// <param name="make">Makes the half for a side.</param>
    /// <returns>A pair of the halves <paramref name="make"/> made, the output half made before the error half.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="make"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="make"/> made nothing for a half; the message names the half.</exception>
    public static OutputErrorPair<T> Build(Func<StreamSide, T> make)
    {
        if (make is null)
        {
            throw new ArgumentNullException(nameof(make), $"A pair of {TypeNames.Of(typeof(T))} cannot be built without a function to make each half.");
        }

        var output = Made(StreamSide.Output, make, null);
        return Of(output, Made(StreamSide.Error, make, output));
    }

    /// <summary>Makes one half and insists something was made, naming the half and what came before it if not.</summary>
    /// <param name="side">Which half is being made.</param>
    /// <param name="make">Makes the half for a side.</param>
    /// <param name="output">The output half already made when the error half is being made; <see langword="null"/> while making the output half.</param>
    /// <returns>What <paramref name="make"/> made for <paramref name="side"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="make"/> made nothing; the message names <paramref name="side"/>.</exception>
    private static T Made(StreamSide side, Func<StreamSide, T> make, T? output)
    {
        var made = make(side);
        return made ?? throw Breach.Of(Nothing(side, make, output)).ToException();
    }

    /// <summary>
    /// Words the failure of a maker that produced nothing for a half: which half, what the pair
    /// would hold, who the maker is, and, for the error half, that the output half had been made
    /// (so the fault lies in how the maker treats the error side). Built only when making fails.
    /// </summary>
    /// <param name="side">The half that came out empty.</param>
    /// <param name="make">The maker that produced nothing.</param>
    /// <param name="output">The output half already made, if any.</param>
    /// <returns>The message for the breach.</returns>
    private static string Nothing(StreamSide side, Func<StreamSide, T> make, T? output)
    {
        var maker = make.Target is { } target ? TypeNames.Of(target.GetType()) : TypeNames.Of(make.Method.DeclaringType ?? typeof(T));
        var earlier = output is null ? string.Empty : $" although the output half was made as {TypeNames.Of(output)}";
        return $"Making the {side.Wording()} of the pair of {TypeNames.Of(typeof(T))} produced nothing{earlier} ({maker} made it).";
    }
}
