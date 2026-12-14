using System.Globalization;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--echo-for</c>: <c>name=times</c> pairs saying how many times in a row particular people's greetings are said.</summary>
internal static class EchoOverrides
{
    /// <summary>Reads the pairs and turns each count into a number.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=3,B*=2</c>.</param>
    /// <param name="own">Each person (or pattern) with their count, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=times</c> and every count is from 1 to <see cref="CommandLine.MostEcho"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, int>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.EchoForOption, "name=times", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, int>>();
        foreach (var (name, times) in pairs)
        {
            if (!int.TryParse(times, NumberStyles.None, CultureInfo.InvariantCulture, out var count) || count is < 1 or > CommandLine.MostEcho)
            {
                problem = $"{CommandLine.EchoForOption} needs a whole number from 1 to {CommandLine.MostEcho} for {name}, not '{times}'.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, count));
        }

        own = read;
        return true;
    }
}
