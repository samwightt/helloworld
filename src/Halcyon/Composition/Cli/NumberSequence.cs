namespace Halcyon.Composition.Cli;

/// <summary>
/// How the numbers of numbered lines run: where they start, how far apart they are, how wide they are written,
/// whether and when they start over, and whether they count up or down. It groups what used to be five separate
/// values (<c>--number-from</c>, <c>--number-step</c>, <c>--number-width</c>, <c>--number-restart</c> and
/// <c>--number-down</c>) that travelled together through the options reader, the delivery settings and the request,
/// and it owns the arithmetic that turns a line's place into its number.
/// </summary>
/// <param name="From">The number the first line of a block gets.</param>
/// <param name="Step">The gap between the numbers of neighbouring lines.</param>
/// <param name="Width">The digits each number is padded to with leading zeros (1 means no padding).</param>
/// <param name="Restart">After how many lines the numbering starts over; 0 means never.</param>
/// <param name="Down">Whether the lines of a block are numbered from the last to the first.</param>
internal sealed record NumberSequence(int From = 1, int Step = 1, int Width = 1, int Restart = 0, bool Down = false)
{
    /// <summary>The largest number <c>--number-from</c> may start at.</summary>
    public const int MostFrom = 1000;

    /// <summary>The largest gap <c>--number-step</c> may give.</summary>
    public const int MostStep = 100;

    /// <summary>The widest padding <c>--number-width</c> may ask for.</summary>
    public const int MostWidth = 6;

    /// <summary>The most lines <c>--number-restart</c> may count before starting over.</summary>
    public const int MostRestart = 1000;

    /// <summary>The plain sequence: 1, 2, 3, ... with no padding, never restarting.</summary>
    public static NumberSequence Plain { get; } = new();

    /// <summary>Works out the text that goes in front of one line.</summary>
    /// <param name="numbering">How the lines are numbered.</param>
    /// <param name="index">The line's place in its round, from 0.</param>
    /// <param name="count">How many lines the round has.</param>
    /// <returns>For example <c>3. </c>; nothing when lines are not numbered.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative or not before <paramref name="count"/>, or the numbering is not a known one.</exception>
    public string Prefix(LineNumbering numbering, int index, int count)
    {
        if (index < 0 || index >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "A line must be one of the round's lines.");
        }

        return numbering.Prefix(From + PositionOf(index, count) * Step, Width);
    }

    /// <summary>Works out how many steps from <see cref="From"/> a line's number is.</summary>
    /// <param name="index">The line's place in the round, from 0.</param>
    /// <param name="count">How many lines the round has.</param>
    /// <returns>The place within its block of lines (the whole round, or <see cref="Restart"/> lines), counted from the end instead when <see cref="Down"/> is set.</returns>
    private int PositionOf(int index, int count)
    {
        var blockSize = Restart == 0 ? count : Restart;
        var position = index % blockSize;
        if (!Down)
        {
            return position;
        }

        var blockStart = index - position;
        var length = Math.Min(blockSize, count - blockStart);
        return length - 1 - position;
    }
}
