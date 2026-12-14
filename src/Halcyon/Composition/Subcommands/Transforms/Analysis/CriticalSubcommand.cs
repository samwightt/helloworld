using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Graphs;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon critical</c>: plans a project by the critical path method from tasks, durations and dependencies.</summary>
internal sealed class CriticalSubcommand : TextInputSubcommand<(bool Chart, int Width)>
{
    private const string Chart = "--chart";
    private const string Width = "--width";

    /// <inheritdoc />
    public override string Name => "critical";

    /// <inheritdoc />
    public override string Summary => "Plan a project by the critical path method: start times, slack and the tasks that cannot slip.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon critical [<file> | -] [{Chart}] [{Width} <10-200>]   (one 'name duration [: dependency ...]' per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Chart];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Chart, int Width) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, 10, 200, 50, out var width, out problem))
        {
            return false;
        }

        options = (parsed.Has(Chart), width);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Chart, int Width) options, string text, SubcommandIo io)
    {
        try
        {
            var plan = CriticalPath.Plan(CriticalPath.Parse(text));
            var nameWidth = plan.Tasks.Max(t => t.Name.Length);
            io.Out.WriteLine($"{"task".PadRight(nameWidth)}  start  finish  slack");
            foreach (var task in plan.Tasks)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{task.Name.PadRight(nameWidth)}  {task.EarliestStart,5:0.##}  {task.EarliestStart + task.Duration,6:0.##}  {task.Slack,5:0.##}{(task.Critical ? "  critical" : string.Empty)}"));
            }

            if (options.Chart)
            {
                var scale = plan.Length > 0 ? options.Width / plan.Length : 0;
                foreach (var task in plan.Tasks)
                {
                    var lead = (int)Math.Round(task.EarliestStart * scale);
                    var bar = Math.Max(task.Duration > 0 ? 1 : 0, (int)Math.Round(task.Duration * scale));
                    io.Out.WriteLine($"{task.Name.PadRight(nameWidth)}  {new string(' ', lead)}{new string(task.Critical ? '#' : '=', bar)}");
                }
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"project length {plan.Length:0.##}; critical path: {string.Join(" -> ", plan.Tasks.Where(t => t.Critical).Select(t => t.Name))}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
