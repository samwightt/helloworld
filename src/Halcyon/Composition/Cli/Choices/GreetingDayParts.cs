namespace Halcyon.Composition.Cli.Choices;

/// <summary>The parts of the day a user may pick with <c>--time-of-day</c>, each supplying its greeting words.</summary>
internal static class GreetingDayParts
{
    /// <summary>The value of <c>--time-of-day</c> that asks for the part of the day it is now.</summary>
    public const string AutoMarker = "auto";

    /// <summary>The parts of the day and what is said in each, in the order they are listed in messages.</summary>
    private static readonly NamedTable<string> Table = new(
        ("morning", "Good morning"),
        ("afternoon", "Good afternoon"),
        ("evening", "Good evening"),
        ("night", "Good night"));

    /// <summary>The part names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the words for a part of the day.</summary>
    /// <param name="name">The part's name, in any case.</param>
    /// <param name="words">The opening words, when the part is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a part of the day.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string words) => Table.TryFind(name, out words);

    /// <summary>Names the part of the day an hour belongs to: morning 5 to 11, afternoon 12 to 16, evening 17 to 20, otherwise night.</summary>
    /// <param name="hour">The hour of the day, 0 to 23.</param>
    /// <returns>The part's name, one of <see cref="Names"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="hour"/> is not from 0 to 23.</exception>
    public static string At(int hour) => hour switch
    {
        < 0 or > 23 => throw new ArgumentOutOfRangeException(nameof(hour), hour, "An hour of the day is from 0 to 23."),
        >= 5 and < 12 => "morning",
        >= 12 and < 17 => "afternoon",
        >= 17 and < 21 => "evening",
        _ => "night",
    };
}
