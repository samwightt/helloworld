using System.Globalization;

namespace Halcyon.Domain.Graphs;

/// <summary>One task of a project plan.</summary>
/// <param name="Name">The task's name.</param>
/// <param name="Duration">How long it takes, not negative.</param>
/// <param name="Dependencies">The tasks that must finish before it can start.</param>
internal sealed record ProjectTask(string Name, double Duration, IReadOnlyList<string> Dependencies);

/// <summary>A task placed in the schedule.</summary>
/// <param name="Name">The task's name.</param>
/// <param name="Duration">How long it takes.</param>
/// <param name="EarliestStart">The soonest it can start.</param>
/// <param name="LatestStart">The latest it can start without delaying the project.</param>
internal sealed record ScheduledTask(string Name, double Duration, double EarliestStart, double LatestStart)
{
    /// <summary>Gets how long the task can slip without delaying the project.</summary>
    public double Slack => LatestStart - EarliestStart;

    /// <summary>Gets whether the task has no slack: any delay to it delays the whole project.</summary>
    public bool Critical => Slack < 1e-9;
}

/// <summary>The critical path method: from tasks with durations and dependencies, works out when each can start, how much it can slip, and the shortest time the whole project can take.</summary>
internal sealed class CriticalPath
{
    /// <summary>The most tasks.</summary>
    public const int MostTasks = 1000;

    private CriticalPath(IReadOnlyList<ScheduledTask> tasks, double length)
    {
        Tasks = tasks;
        Length = length;
    }

    /// <summary>Gets the tasks in dependency order (a task always comes after the tasks it waits for).</summary>
    public IReadOnlyList<ScheduledTask> Tasks { get; }

    /// <summary>Gets the shortest time in which the whole project can finish.</summary>
    public double Length { get; }

    /// <summary>Reads tasks, one per line as <c>name duration</c>, optionally followed by <c>: dependency dependency...</c>. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The tasks in the order written.</returns>
    /// <exception cref="FormatException">A line is malformed, a name repeats, or there are no tasks or too many.</exception>
    public static IReadOnlyList<ProjectTask> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var tasks = new List<ProjectTask>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Split('#')[0];
            if (line.Trim().Length == 0)
            {
                continue;
            }

            var halves = line.Split(':');
            var head = halves[0].Split([' ', '\t', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (halves.Length > 2
                || head.Length != 2
                || !double.TryParse(head[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var duration)
                || !double.IsFinite(duration) || duration < 0)
            {
                throw new FormatException($"Line {number}: expected 'name duration' or 'name duration : dependency ...'.");
            }

            if (tasks.Any(t => t.Name == head[0]))
            {
                throw new FormatException($"Line {number}: the task {head[0]} appears twice.");
            }

            var dependencies = halves.Length == 2 ? halves[1].Split([' ', '\t', ',', '\r'], StringSplitOptions.RemoveEmptyEntries).Distinct().ToList() : [];
            tasks.Add(new ProjectTask(head[0], duration, dependencies));
        }

        if (tasks.Count is 0 or > MostTasks)
        {
            throw new FormatException($"Give 1 to {MostTasks} tasks, not {tasks.Count}.");
        }

        return tasks;
    }

    /// <summary>Schedules a project.</summary>
    /// <param name="tasks">The tasks.</param>
    /// <returns>The schedule.</returns>
    /// <exception cref="ArgumentException">A task waits for an unknown task or itself, or the dependencies form a cycle.</exception>
    public static CriticalPath Plan(IReadOnlyList<ProjectTask> tasks)
    {
        var byName = tasks.ToDictionary(t => t.Name);
        foreach (var task in tasks)
        {
            foreach (var dependency in task.Dependencies)
            {
                if (!byName.ContainsKey(dependency))
                {
                    throw new ArgumentException($"{task.Name} waits for {dependency}, which is not a task.");
                }

                if (dependency == task.Name)
                {
                    throw new ArgumentException($"{task.Name} cannot wait for itself.");
                }
            }
        }

        var order = Order(tasks, byName);
        var start = new Dictionary<string, double>();
        foreach (var task in order)
        {
            start[task.Name] = task.Dependencies.Count == 0 ? 0 : task.Dependencies.Max(d => start[d] + byName[d].Duration);
        }

        var length = order.Max(t => start[t.Name] + t.Duration);
        var latestFinish = order.ToDictionary(t => t.Name, _ => length);
        foreach (var task in Enumerable.Reverse(order))
        {
            var latestStart = latestFinish[task.Name] - task.Duration;
            foreach (var dependency in task.Dependencies)
            {
                latestFinish[dependency] = Math.Min(latestFinish[dependency], latestStart);
            }
        }

        return new CriticalPath([.. order.Select(t => new ScheduledTask(t.Name, t.Duration, start[t.Name], latestFinish[t.Name] - t.Duration))], length);
    }

    private static List<ProjectTask> Order(IReadOnlyList<ProjectTask> tasks, Dictionary<string, ProjectTask> byName)
    {
        var remaining = tasks.ToDictionary(t => t.Name, t => t.Dependencies.Count);
        var dependants = tasks.SelectMany(t => t.Dependencies.Select(d => (d, t.Name))).ToLookup(x => x.d, x => x.Name);
        var ready = new Queue<string>(tasks.Where(t => remaining[t.Name] == 0).Select(t => t.Name));
        var order = new List<ProjectTask>();
        while (ready.Count > 0)
        {
            var name = ready.Dequeue();
            order.Add(byName[name]);
            foreach (var next in dependants[name])
            {
                if (--remaining[next] == 0)
                {
                    ready.Enqueue(next);
                }
            }
        }

        if (order.Count != tasks.Count)
        {
            var stuck = tasks.Where(t => remaining[t.Name] > 0).Select(t => t.Name);
            throw new ArgumentException($"The dependencies form a cycle through {string.Join(", ", stuck)}.");
        }

        return order;
    }
}
