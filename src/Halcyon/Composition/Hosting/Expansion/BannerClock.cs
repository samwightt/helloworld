using System.Globalization;
using System.Text;
using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--header</c> and <c>--footer</c> mention the moment the run happens: <c>{date}</c> becomes
/// <c>2026-12-14</c>, <c>{time}</c> becomes <c>09:30</c>, <c>{year}</c> becomes <c>2026</c> and <c>{weekday}</c>
/// becomes the English name of the day, <c>Monday</c>; <c>{month}</c> becomes the English month, <c>December</c>, and <c>{day}</c> the day of the month, <c>14</c>. Like <see cref="AutomaticDayPart"/> the clock is read
/// here, before parsing, so the parser (and <c>BannerText</c>, which fills the counting placeholders) stay pure
/// functions of their input and tests can supply any moment they like. A doubled brace (<c>{{date}}</c>) is left
/// alone, so it still prints a literal <c>{date}</c>.
/// </summary>
internal static class BannerClock
{
    /// <summary>The clock placeholders and the .NET date format each one is written with; adding a placeholder is one row.</summary>
    private static readonly (string Placeholder, string Format)[] Placeholders =
    [
        ("{date}", "yyyy-MM-dd"),
        ("{time}", "HH:mm"),
        ("{year}", "yyyy"),
        ("{weekday}", "dddd"),
        ("{month}", "MMMM"),
        ("{day}", "dd"),
    ];

    /// <summary>Fills the clock placeholders of every <c>--header</c> and <c>--footer</c> value.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="now">Gives the current local time; not called unless a banner uses a clock placeholder.</param>
    /// <returns>The arguments with the placeholders replaced; the same arguments when no banner uses one.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Expand(IReadOnlyList<string> args, Func<DateTime> now)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(now);

        var moment = new Lazy<DateTime>(now);
        List<string>? expanded = null;
        for (var index = 0; index < args.Count - 1; index++)
        {
            if (args[index] is not (CommandLine.HeaderOption or CommandLine.FooterOption or CommandLine.RoundHeaderOption or CommandLine.RoundFooterOption or CommandLine.RoundDividerOption))
            {
                continue;
            }

            var filled = Fill(args[index + 1], moment);
            if (filled != args[index + 1])
            {
                expanded ??= [.. args];
                expanded[index + 1] = filled;
            }
        }

        return expanded ?? args;
    }

    /// <summary>Replaces the unescaped clock placeholders in a banner.</summary>
    private static string Fill(string text, Lazy<DateTime> moment)
    {
        var result = new StringBuilder();
        for (var index = 0; index < text.Length; index++)
        {
            if (string.CompareOrdinal(text, index, "{{", 0, 2) == 0)
            {
                result.Append("{{");
                index++;
            }
            else if (Placeholders.FirstOrDefault(known => string.CompareOrdinal(text, index, known.Placeholder, 0, known.Placeholder.Length) == 0) is { Placeholder: not null } match)
            {
                result.Append(moment.Value.ToString(match.Format, CultureInfo.InvariantCulture));
                index += match.Placeholder.Length - 1;
            }
            else
            {
                result.Append(text[index]);
            }
        }

        return result.ToString();
    }
}
