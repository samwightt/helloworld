using Halcyon.Composition.Cli.Options;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>What the user chose about how the lines are delivered: how often, where to, how numbered, and with what around them.</summary>
/// <param name="Times">How many times the greetings are printed.</param>
/// <param name="RoundGap">Blank lines between rounds.</param>
/// <param name="Target">Where the greetings go; <see langword="null"/> for the screen.</param>
/// <param name="ToStandardError">Whether the screen output goes to the error stream.</param>
/// <param name="Numbering">How the lines are numbered.</param>
/// <param name="NumberFrom">The first number.</param>
/// <param name="NumberStep">The gap between the numbers of neighbouring lines.</param>
/// <param name="NumberWidth">The digits each number is padded to.</param>
/// <param name="NumberRestart">After how many lines the numbering starts over; 0 for never.</param>
/// <param name="NumberDown">Whether the lines are numbered from the last to the first.</param>
/// <param name="Header">A line before the greetings, if any.</param>
/// <param name="Footer">A line after the greetings, if any.</param>
internal sealed record Delivery(int Times, int RoundGap, OutputTarget? Target, bool ToStandardError, LineNumbering Numbering, int NumberFrom, int NumberStep, int NumberWidth, int NumberRestart, bool NumberDown, string? Header, string? Footer)
{
    /// <summary>Reads the delivery options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="delivery">What was chosen.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every delivery option is valid.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out Delivery delivery, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        delivery = new Delivery(1, 0, null, false, LineNumbering.None, 1, 1, 1, 0, false, null, null);
        if (!OutputOptions.TryRead(values, out var destination, out problem)
            || !NumberingOptions.TryRead(values, out var numbering, out var numberFrom, out problem)
            || !NumberingOptions.TryReadStep(values, numbering, out var numberStep, out problem)
            || !NumberingOptions.TryReadWidth(values, numbering, out var numberWidth, out problem)
            || !NumberingOptions.TryReadRestart(values, numbering, out var numberRestart, out problem)
            || !NumberingOptions.TryReadDown(values, numbering, out var numberDown, out problem)
            || !WholeNumberOption.TryRead(values, CommandLine.RepeatOption, 1, GreetingRequest.MostTimes, out var times, out problem)
            || !PrintableTextOptions.TryRead(values, [CommandLine.HeaderOption, CommandLine.FooterOption], out problem)
            || !WholeNumberOption.TryRead(values, CommandLine.RoundGapOption, 0, GreetingRequest.MostRoundGap, out var gap, out problem))
        {
            return false;
        }

        delivery = new Delivery(
            times ?? 1,
            gap ?? 0,
            destination.Target,
            destination.ToStandardError,
            numbering,
            numberFrom,
            numberStep,
            numberWidth,
            numberRestart,
            numberDown,
            values.GetValueOrDefault(CommandLine.HeaderOption),
            values.GetValueOrDefault(CommandLine.FooterOption));
        return true;
    }
}
