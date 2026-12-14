namespace Halcyon.Output.Terminals.Streams;

/// <summary>Which half of an <see cref="OutputErrorPair{T}"/> something concerns, so a failure can say which half it was.</summary>
internal enum StreamSide
{
    /// <summary>The stream for normal output.</summary>
    Output,

    /// <summary>The stream for errors.</summary>
    Error,
}

/// <summary>Words for a <see cref="StreamSide"/>, so every message about a half of a pair names it the same way.</summary>
internal static class StreamSides
{
    /// <summary>Names a side as a person would in a failure message.</summary>
    /// <param name="side">The side to name.</param>
    /// <returns>"output half" or "error half".</returns>
    public static string Wording(this StreamSide side) => side == StreamSide.Error ? "error half" : "output half";
}
