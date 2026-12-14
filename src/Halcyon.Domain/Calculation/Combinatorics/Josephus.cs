namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The Josephus problem: people stand in a circle and every k-th one is eliminated until a single survivor remains.</summary>
internal static class Josephus
{
    /// <summary>The most people in the circle.</summary>
    public const int MostPeople = 10_000;

    /// <summary>The largest step size.</summary>
    public const int MostSkip = 1_000_000;

    /// <summary>Lists the people in the order they are eliminated, counting from the first person.</summary>
    /// <param name="people">1 to <see cref="MostPeople" />.</param>
    /// <param name="skip">Count this many people (including the one the count starts on) and eliminate the last; 1 to <see cref="MostSkip" />.</param>
    /// <returns>The positions (counted from 1) in elimination order; the last entry is the survivor.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static IReadOnlyList<int> Order(int people, int skip)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(people, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(people, MostPeople);
        ArgumentOutOfRangeException.ThrowIfLessThan(skip, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(skip, MostSkip);
        var circle = Enumerable.Range(1, people).ToList();
        var order = new List<int>(people);
        var index = 0;
        while (circle.Count > 0)
        {
            index = (int)((index + skip - 1L) % circle.Count);
            order.Add(circle[index]);
            circle.RemoveAt(index);
        }

        return order;
    }

    /// <summary>Finds the survivor directly with the recurrence, without simulating the circle.</summary>
    /// <param name="people">1 to <see cref="MostPeople" />.</param>
    /// <param name="skip">1 to <see cref="MostSkip" />.</param>
    /// <returns>The survivor's position, counted from 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static int Survivor(int people, int skip)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(people, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(people, MostPeople);
        ArgumentOutOfRangeException.ThrowIfLessThan(skip, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(skip, MostSkip);
        var survivor = 0;
        for (var count = 2; count <= people; count++)
        {
            survivor = (int)((survivor + (long)skip) % count);
        }

        return survivor + 1;
    }
}
