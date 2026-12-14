using System.Globalization;

namespace Halcyon.Domain.Schedules;

/// <summary>
/// A five-field cron schedule (<c>minute hour day-of-month month day-of-week</c>) that can list when it next fires.
/// Fields accept <c>*</c>, numbers, ranges (<c>1-5</c>), lists (<c>1,3,5</c>) and steps (<c>*/15</c>, <c>10-30/5</c>);
/// day-of-week is 0-7 with both 0 and 7 meaning Sunday. As in classic cron, when both day-of-month and day-of-week are
/// restricted a day matches if either does.
/// </summary>
internal sealed class CronExpression
{
    private static readonly (string Name, int Least, int Most)[] Fields =
        [("minute", 0, 59), ("hour", 0, 23), ("day of month", 1, 31), ("month", 1, 12), ("day of week", 0, 7)];

    private readonly bool[] _minutes;
    private readonly bool[] _hours;
    private readonly bool[] _daysOfMonth;
    private readonly bool[] _months;
    private readonly bool[] _daysOfWeek;
    private readonly bool _anyDayOfMonth;
    private readonly bool _anyDayOfWeek;

    private CronExpression(string[] fields)
    {
        _minutes = Parse(fields[0], 0);
        _hours = Parse(fields[1], 1);
        _daysOfMonth = Parse(fields[2], 2);
        _months = Parse(fields[3], 3);
        _daysOfWeek = Parse(fields[4], 4);
        _daysOfWeek[0] |= _daysOfWeek[7];
        _anyDayOfMonth = fields[2].StartsWith('*');
        _anyDayOfWeek = fields[4].StartsWith('*');
    }

    /// <summary>Parses a schedule.</summary>
    /// <param name="text">Five whitespace-separated fields.</param>
    /// <returns>The schedule.</returns>
    /// <exception cref="FormatException">The text does not have five fields, or a field is malformed or out of range.</exception>
    public static CronExpression Parse(string text)
    {
        var fields = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return fields.Length == 5
            ? new CronExpression(fields)
            : throw new FormatException($"A cron schedule needs five fields (minute hour day-of-month month day-of-week), not {fields.Length}.");
    }

    /// <summary>Lists the next times the schedule fires.</summary>
    /// <param name="after">The moment to start from; the first result is strictly later (seconds are ignored).</param>
    /// <param name="count">How many times to list.</param>
    /// <returns>Up to <paramref name="count" /> times, each on a whole minute; fewer if none occur within eight years (for example 31 February).</returns>
    public IReadOnlyList<DateTime> Next(DateTime after, int count)
    {
        var results = new List<DateTime>();
        var start = new DateTime(after.Year, after.Month, after.Day, after.Hour, after.Minute, 0).AddMinutes(1);
        var limit = start.AddYears(8);
        for (var day = start.Date; day <= limit && results.Count < count; day = day.AddDays(1))
        {
            if (!MatchesDay(day))
            {
                continue;
            }

            for (var hour = 0; hour < 24 && results.Count < count; hour++)
            {
                for (var minute = 0; minute < 60 && results.Count < count; minute++)
                {
                    var moment = day.AddHours(hour).AddMinutes(minute);
                    if (_hours[hour] && _minutes[minute] && moment >= start)
                    {
                        results.Add(moment);
                    }
                }
            }
        }

        return results;
    }

    private bool MatchesDay(DateTime day)
    {
        if (!_months[day.Month])
        {
            return false;
        }

        var ofMonth = _daysOfMonth[day.Day];
        var ofWeek = _daysOfWeek[(int)day.DayOfWeek];
        return _anyDayOfMonth || _anyDayOfWeek ? ofMonth && ofWeek : ofMonth || ofWeek;
    }

    private static bool[] Parse(string field, int index)
    {
        var (name, least, most) = Fields[index];
        var allowed = new bool[most + 1];
        foreach (var part in field.Split(','))
        {
            var pieces = part.Split('/');
            if (pieces.Length > 2)
            {
                throw Bad(name, field);
            }

            var step = pieces.Length == 2 ? Number(pieces[1], name, field) : 1;
            if (step < 1)
            {
                throw Bad(name, field);
            }

            var (from, to) = Range(pieces[0], least, most, name, field, hasStep: pieces.Length == 2);
            for (var value = from; value <= to; value += step)
            {
                allowed[value] = true;
            }
        }

        return allowed;
    }

    private static (int From, int To) Range(string text, int least, int most, string name, string field, bool hasStep)
    {
        if (text == "*")
        {
            return (least, most);
        }

        var ends = text.Split('-');
        if (ends.Length > 2)
        {
            throw Bad(name, field);
        }

        var low = Number(ends[0], name, field);
        var high = ends.Length == 2 ? Number(ends[1], name, field) : hasStep ? most : low;
        if (low < least || high > most || low > high)
        {
            throw new FormatException($"The {name} field '{field}' is outside {least}-{most}.");
        }

        return (low, high);
    }

    private static int Number(string text, string name, string field) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : throw Bad(name, field);

    private static FormatException Bad(string name, string field) => new($"The {name} field '{field}' is not valid.");
}
