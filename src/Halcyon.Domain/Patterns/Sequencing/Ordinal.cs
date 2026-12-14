using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Sequencing;

/// <summary>
/// Where one member stands among several, counted from one: "layer 2 of 5". Failures about layers and
/// rules used to count from zero or one at each site and add or subtract the difference inline; an
/// ordinal is built from the zero-based index the loop already has and says the place the same way
/// everywhere.
/// </summary>
internal readonly record struct Ordinal
{
    /// <summary>Records a place from a zero-based index.</summary>
    /// <param name="index">The zero-based index of the member.</param>
    /// <param name="count">How many members there are; at least one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The count is below one or the index is not within it.</exception>
    public Ordinal(int index, int count)
    {
        Bounds.AtLeast(count, 1, "The number of members in a sequence");
        Bounds.Within(index, count, "The index of a member");
        Number = index + 1;
        Count = count;
    }

    /// <summary>Gets the one-based number of the member.</summary>
    public int Number { get; }

    /// <summary>Gets how many members there are.</summary>
    public int Count { get; }

    /// <summary>Gets whether the member is the first of at least two.</summary>
    public bool IsFirst => Count > 1 && Number == 1;

    /// <summary>Gets whether the member is the last of at least two.</summary>
    public bool IsLast => Count > 1 && Number == Count;

    /// <summary>Makes a place from a one-based number, as the layer stacks count.</summary>
    /// <param name="number">The one-based number of the member.</param>
    /// <param name="count">How many members there are.</param>
    /// <returns>The place.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is not from one to the count.</exception>
    public static Ordinal Numbered(int number, int count) => new(number - 1, count);

    /// <summary>Words the place with the kind of member: "layer 2 of 5".</summary>
    /// <param name="noun">What the member is, in lower case.</param>
    /// <returns>The place, such as "rule 1 of 3".</returns>
    /// <exception cref="ArgumentException">The noun is blank.</exception>
    public string Of(string noun) => $"{Presence.NotBlank(noun, "What a member is").Trim()} {Number} of {Count}";

    /// <summary>Words the place to start a sentence: "Layer 2 of 5".</summary>
    /// <param name="noun">What the member is, in lower case.</param>
    /// <returns>The place with a capital letter.</returns>
    /// <exception cref="ArgumentException">The noun is blank.</exception>
    public string Starting(string noun)
    {
        var place = Of(noun);
        return char.ToUpperInvariant(place[0]) + place[1..];
    }
}
