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

        return EntryList.TryRead(text, CommandLine.EchoCycleOption, "count", (string entry, out int count, out string? failure) =>
        {
            failure = null;
            if (int.TryParse(entry, NumberStyles.None, CultureInfo.InvariantCulture, out count) && count is >= 1 and <= CommandLine.MostEcho)
            {
                return true;
            }

            failure = $"{CommandLine.EchoCycleOption} needs whole numbers from 1 to {CommandLine.MostEcho}, not '{entry}'.";
            return false;
        }, out cycle, out problem);
    }
}
