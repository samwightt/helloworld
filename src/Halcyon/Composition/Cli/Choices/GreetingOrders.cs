using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The orders a user may put several names in with <c>--order</c>, each a function from the names as typed to the names as greeted.</summary>
internal static class GreetingOrders
{
    /// <summary>The orders, in the order they are listed in messages; the ordering rules themselves are the domain's <see cref="NameOrders"/>.</summary>
    private static readonly NamedTable<Func<IReadOnlyList<string>, IReadOnlyList<string>>> Table = new(
        ("given", NameOrders.Given),
        ("ascending", NameOrders.Ascending),
        ("descending", NameOrders.Descending),
        ("reversed", NameOrders.Reversed),
        ("shortest", NameOrders.Shortest),
        ("longest", NameOrders.Longest),
        ("surname", NameOrders.BySurname),
        ("outside-in", NameOrders.OutsideIn),
        ("length-alpha", NameOrders.ByLengthThenAlphabet),
        ("interleaved", NameOrders.Interleaved),
        ("vowels", NameOrders.MostVowelsFirst),
        ("middle-out", NameOrders.MiddleOut),
        ("short-long", NameOrders.ShortAndLongAlternating),
        ("rotated", NameOrders.Rotated),
        ("consonants", NameOrders.MostConsonantsFirst),
        ("palindromes", NameOrders.PalindromesFirst),
        ("last-letter", NameOrders.ByLastLetter),
        ("distinct-letters", NameOrders.MostDistinctLettersFirst));

    /// <summary>The order names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the function that puts names in an order.</summary>
    /// <param name="name">The order name, in any case.</param>
    /// <param name="arrange">Puts names in the order, keeping the typed order of names that compare equal, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names an order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<IReadOnlyList<string>, IReadOnlyList<string>> arrange) => Table.TryFind(name, out arrange!);
}
