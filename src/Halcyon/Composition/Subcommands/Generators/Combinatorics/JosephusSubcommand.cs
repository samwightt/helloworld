using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon josephus</c>: plays the Josephus elimination game and names the survivor.</summary>
internal sealed class JosephusSubcommand : OptionsSubcommand<(IReadOnlyList<string> Names, int Skip)>
{
    private const string People = "--people";
    private const string Names = "--names";
    private const string Skip = "--skip";

    /// <inheritdoc />
    public override string Name => "josephus";

    /// <inheritdoc />
    public override string Summary => "Play the Josephus problem: every k-th person in a circle is eliminated until one survives.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon josephus [{People} <n> | {Names} <a,b,c>] [{Skip} <k>]   (default 7 people, every 3rd)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [People, Names, Skip];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (IReadOnlyList<string> Names, int Skip) options, out string? problem)
    {
        options = default;
        if (parsed.TryGet(People, out _) && parsed.TryGet(Names, out _))
        {
            problem = $"{People} and {Names} cannot be used together.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Skip, 1, Josephus.MostSkip, 3, out var skip, out problem)
            || !parsed.TryGetBoundedNumber(People, 1, Josephus.MostPeople, 7, out var people, out problem))
        {
            return false;
        }

        IReadOnlyList<string> names = [.. Enumerable.Range(1, people).Select(number => number.ToString(System.Globalization.CultureInfo.InvariantCulture))];
        if (parsed.TryGet(Names, out var text))
        {
            names = [.. text.Split(',', StringSplitOptions.TrimEntries)];
            if (names.Any(name => name.Length == 0) || names.Count > Josephus.MostPeople)
            {
                problem = $"{Names} needs 1 to {Josephus.MostPeople} non-empty names separated by commas.";
                return false;
            }
        }

        options = (names, skip);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((IReadOnlyList<string> Names, int Skip) options, SubcommandIo io)
    {
        var order = Josephus.Order(options.Names.Count, options.Skip);
        io.Out.WriteLine($"{options.Names.Count} {(options.Names.Count == 1 ? "person" : "people")}, eliminating every {options.Skip}{Ordinal(options.Skip)}");
        io.Out.WriteLine($"order out: {string.Join(' ', order.Take(order.Count - 1).Select(position => options.Names[position - 1]))}".TrimEnd());
        io.Out.WriteLine($"survivor: {options.Names[order[^1] - 1]} (position {order[^1]})");
        return ExitCode.Success;
    }

    private static string Ordinal(int number) =>
        (number % 100) is >= 11 and <= 13 ? "th" : (number % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };
}
