namespace Halcyon.Application.ExitCodes;

/// <summary>
/// What the conventional exit codes of a process mean, held as a table of bands rather than a chain of
/// comparisons, so a failure message can say "1 (failure)" or "143 (signal 15)" instead of a bare
/// number. Codes outside every band are "custom": the application's own.
/// </summary>
internal static class ExitCodeMeaning
{
    /// <summary>The name of a code that no band covers.</summary>
    public const string Custom = "custom";

    /// <summary>The conventional bands, in ascending order and not overlapping.</summary>
    private static readonly Band[] Bands =
    [
        new(0, 0, "success", 0),
        new(1, 1, "failure", 0),
        new(2, 2, "misuse", 0),
        new(126, 126, "not executable", 0),
        new(127, 127, "not found", 0),
        new(129, 255, "signal", 128),
    ];

    /// <summary>Names the meaning of an exit code.</summary>
    /// <param name="value">The exit code's number.</param>
    /// <returns>
    /// The band's name, followed by the number it counts from when the band has an offset
    /// ("signal 15" for 143), or <see cref="Custom"/> when no band covers <paramref name="value"/>.
    /// </returns>
    public static string Of(int value)
    {
        var band = Array.Find(Bands, candidate => value >= candidate.Min && value <= candidate.Max);
        if (band is null)
        {
            return Custom;
        }

        return band.Offset == 0 ? band.Name : $"{band.Name} {value - band.Offset}";
    }

    /// <summary>One band of exit codes.</summary>
    /// <param name="Min">The lowest code in the band.</param>
    /// <param name="Max">The highest code in the band.</param>
    /// <param name="Name">What codes in the band mean.</param>
    /// <param name="Offset">What is subtracted from a code to give the number that follows the name; zero for none.</param>
    private sealed record Band(int Min, int Max, string Name, int Offset);
}
