using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Calendars;

/// <summary>
/// Draws one month as a text calendar: a centred title, a row of weekday abbreviations and the days in weeks, with marked days followed by a <c>*</c>.
/// </summary>
internal static class MonthCalendar
{
    private static readonly string[] Months =
        ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

    private static readonly string[] Weekdays = ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"];

    /// <summary>The width of a drawn week (seven cells of three characters, without the last space).</summary>
    public const int Width = 20;

    /// <summary>
    /// Draws a month.
    /// </summary>
    /// <param name="year">The year, from 1 to 9999.</param>
    /// <param name="month">The month, from 1 to 12.</param>
    /// <param name="firstDay">The weekday each row starts on.</param>
    /// <param name="marked">The days of the month to mark, or <see langword="null" /> for none.</param>
    /// <returns>The title line, the weekday line and one line per week, joined by <c>\n</c>, without trailing spaces.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="year" />, <paramref name="month" />, <paramref name="firstDay" /> or a marked day is out of range.</exception>
    public static string Render(int year, int month, DayOfWeek firstDay, IReadOnlyCollection<int>? marked = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        if (!Enum.IsDefined(firstDay))
        {
            throw new ArgumentOutOfRangeException(nameof(firstDay), firstDay, "Not a weekday.");
        }

        var days = DateTime.DaysInMonth(year, month);
        if (marked?.Any(day => day < 1 || day > days) == true)
        {
            throw new ArgumentOutOfRangeException(nameof(marked), $"The month has days 1 to {days}.");
        }

        var title = $"{Months[month - 1]} {year.ToString(CultureInfo.InvariantCulture)}";
        var lines = new List<string>
        {
            title.PadLeft((Width + title.Length) / 2),
            string.Join(' ', Enumerable.Range(0, 7).Select(index => Weekdays[((int)firstDay + index) % 7])),
        };

        var offset = (((int)new DateTime(year, month, 1).DayOfWeek - (int)firstDay) + 7) % 7;
        var line = new StringBuilder(new string(' ', offset * 3));
        for (var day = 1; day <= days; day++)
        {
            line.Append(day.ToString(CultureInfo.InvariantCulture).PadLeft(2)).Append(marked?.Contains(day) == true ? '*' : ' ');
            if ((offset + day) % 7 == 0 || day == days)
            {
                lines.Add(line.ToString().TrimEnd());
                line.Clear();
            }
        }

        return string.Join('\n', lines);
    }
}
