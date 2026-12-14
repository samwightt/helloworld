using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Calculation;

/// <summary>Draws month calendars as text, with optional marked days and week numbers.</summary>
internal static class MonthCalendar
{
    /// <summary>The earliest year drawn.</summary>
    public const int LeastYear = 1;

    /// <summary>The latest year drawn.</summary>
    public const int MostYear = 9999;

    /// <summary>Draws one month.</summary>
    /// <param name="year"><see cref="LeastYear" /> to <see cref="MostYear" />.</param>
    /// <param name="month">1 to 12.</param>
    /// <param name="weekStart">The day each row begins on.</param>
    /// <param name="marked">Days of the month to flag with a star; days outside the month are ignored.</param>
    /// <returns>The lines: a centred title, the weekday header, then one line per week. Each is 20 characters wide.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="year" /> or <paramref name="month" /> is out of range.</exception>
    public static IReadOnlyList<string> Month(int year, int month, DayOfWeek weekStart, IReadOnlySet<int> marked)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, LeastYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, MostYear);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        ArgumentNullException.ThrowIfNull(marked);
        const int width = 20;
        var title = $"{CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month)} {year}";
        var lines = new List<string>
        {
            title.PadLeft(((width - title.Length) / 2) + title.Length).PadRight(width),
            string.Join(' ', Enumerable.Range(0, 7).Select(offset => CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedDayName((DayOfWeek)(((int)weekStart + offset) % 7))[..2])),
        };

        var days = DateTime.DaysInMonth(year, month);
        var column = ((int)new DateOnly(year, month, 1).DayOfWeek - (int)weekStart + 7) % 7;
        var row = new StringBuilder(new string(' ', column * 3));
        for (var day = 1; day <= days; day++)
        {
            row.Append(day.ToString(CultureInfo.InvariantCulture).PadLeft(2)).Append(marked.Contains(day) ? '*' : ' ');
            if (++column == 7 || day == days)
            {
                lines.Add(row.ToString().TrimEnd().PadRight(width));
                row.Clear();
                column = 0;
            }
        }

        return lines;
    }

    /// <summary>Draws every month of a year, each month under the last.</summary>
    /// <param name="year">The year.</param>
    /// <param name="weekStart">The day each row begins on.</param>
    /// <param name="marked">Days of each month to flag.</param>
    /// <returns>The lines, with a blank line between months.</returns>
    public static IReadOnlyList<string> Year(int year, DayOfWeek weekStart, IReadOnlySet<int> marked)
    {
        var lines = new List<string>();
        for (var month = 1; month <= 12; month++)
        {
            lines.AddRange(lines.Count == 0 ? [] : [string.Empty]);
            lines.AddRange(Month(year, month, weekStart, marked));
        }

        return lines;
    }
}
