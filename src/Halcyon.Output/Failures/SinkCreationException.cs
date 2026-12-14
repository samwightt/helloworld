using Halcyon.Domain.Patterns;
using Halcyon.Output.Terminals.Streams;

namespace Halcyon.Output.Failures;

/// <summary>
/// A line sink could not be made for one half of a stream pair. Says which half it was and which writers the
/// pair holds, so a factory that fails reports where in the terminal being built it did.
/// </summary>
internal sealed class SinkCreationException : OutputFailure
{
    /// <summary>Creates the exception.</summary>
    /// <param name="side">Which half the sink was for.</param>
    /// <param name="streams">The streams the sink was to write to.</param>
    /// <param name="cause">What the factory threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public SinkCreationException(StreamSide side, StreamPair streams, Exception cause)
        : base(Wording(side, streams, cause), cause)
    {
        Side = side;
    }

    /// <summary>Which half of the pair the sink was for.</summary>
    public StreamSide Side { get; }

    /// <inheritdoc />
    protected override string Doing => "making a sink";

    /// <summary>Words the failure.</summary>
    /// <param name="side">Which half the sink was for.</param>
    /// <param name="streams">The streams the sink was to write to.</param>
    /// <param name="cause">What the factory threw.</param>
    /// <returns>"Could not make the error half's sink over error StringWriter (output is a different writer): reason".</returns>
    private static string Wording(StreamSide side, StreamPair streams, Exception cause) =>
        $"Could not make the sink for the {side.Wording()} ({Argument.NotNull(streams).Describe()}): {Argument.NotNull(cause).Message}";
}
