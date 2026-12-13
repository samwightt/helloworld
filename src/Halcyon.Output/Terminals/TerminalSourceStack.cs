namespace Halcyon.Output.Terminals;

/// <summary>
/// Assembles the production layers around a terminal source, in one place, like the other
/// "stack" classes of the output layer (<see cref="LineSinkStack"/>, <see cref="FormatterStack"/>,
/// <see cref="LineSinkFactoryStack"/>): today the source's terminal is checked, so a source that
/// opens no terminal fails where it happened. It was the last place that chose a "checked"
/// decorator inline, so with it every layer of the output side is chosen by a stack.
/// </summary>
internal static class TerminalSourceStack
{
    /// <summary>Wraps a terminal source in the standard layers.</summary>
    /// <param name="source">The source to make safe.</param>
    /// <returns>A source that opens terminals with <paramref name="source"/> and verifies each one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static ITerminalSource Safe(ITerminalSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var checkedTerminals = CheckedTerminalSource.Over(source);
        return checkedTerminals;
    }
}
