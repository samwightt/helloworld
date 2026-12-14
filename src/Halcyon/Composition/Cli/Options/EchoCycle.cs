using System.Globalization;
using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--echo-cycle</c>: a comma-separated list of counts handed out to the people greeted in turn.</summary>
internal static class EchoCycle
{
    /// <summary>Reads the list and checks each count.</summary>
    /// <param name="text">What the user typed, such as <c>1,2,3</c>.</param>
    /// <param name="cycle">The counts, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every count is a whole number from 1 to <see cref="CommandLine.MostEcho"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<int> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var entries))
        {
            problem = $"{CommandLine.EchoCycleOption} has an empty count in its list.";
            return false;
        }

        var read = new List<int>();
        foreach (var entry in entries)
        {
            if (!int.TryParse(entry, NumberStyles.None, CultureInfo.InvariantCulture, out var count) || count is < 1 or > CommandLine.MostEcho)
            {
                problem = $"{CommandLine.EchoCycleOption} needs whole numbers from 1 to {CommandLine.MostEcho}, not '{entry}'.";
                return false;
            }

            read.Add(count);
        }

        cycle = read;
        return true;
    }
}
