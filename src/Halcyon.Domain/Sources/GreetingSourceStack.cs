namespace Halcyon.Domain.Sources;

/// <summary>
/// Assembles the production view of a greeting source, in one place: the source as supplied,
/// wrapped by the checks that make its promises hold. Knowing which decorators a source is
/// consumed through, and in what order, is this class's whole job, as <c>LineSinkStack</c> does
/// for sinks, so a caller says "this source, made safe to consume" and a new check (a limit, an
/// audit) is added here and nowhere else.
/// </summary>
internal static class GreetingSourceStack
{
    /// <summary>Makes a source safe to consume.</summary>
    /// <param name="source">The source as supplied.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s greetings and fails clearly if it ever supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static IGreetingSource Safe(IGreetingSource source)
    {
        var checkedSource = CheckedGreetingSource.Over(source);
        return checkedSource;
    }
}
