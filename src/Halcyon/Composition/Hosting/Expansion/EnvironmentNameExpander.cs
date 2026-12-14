using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets a marker such as <c>:user</c> stand, in the value of <c>--name</c>, alone or in a list (<c>--name :user,Ada</c>),
/// for a name the process's environment holds: the person running the program (<see cref="User"/>) or the computer (<see cref="Host"/>).
/// </summary>
internal sealed class EnvironmentNameExpander : IArgumentExpander
{
    /// <summary>Stands for the person running the program, from <c>USER</c> or <c>USERNAME</c> (Windows).</summary>
    public static EnvironmentNameExpander User { get; } = new(":user", "who you are", "USER", "USERNAME");

    /// <summary>Stands for the computer the program runs on, from <c>HOSTNAME</c> or <c>COMPUTERNAME</c> (Windows).</summary>
    public static EnvironmentNameExpander Host { get; } = new(":host", "this computer's name", "HOSTNAME", "COMPUTERNAME");

    /// <summary>What stands for the name in a name list.</summary>
    private readonly string marker;

    /// <summary>Words what the name is, for the message shown when no variable holds it.</summary>
    private readonly string meaning;

    /// <summary>The variables that may hold the name, tried in order.</summary>
    private readonly string[] variables;

    /// <summary>Creates an expander for one marker.</summary>
    /// <param name="marker">What stands for the name, such as <c>:user</c>.</param>
    /// <param name="meaning">What the name is, such as <c>who you are</c>.</param>
    /// <param name="variables">The environment variables that may hold the name, tried in order.</param>
    public EnvironmentNameExpander(string marker, string meaning, params string[] variables)
    {
        this.marker = marker;
        this.meaning = meaning;
        this.variables = variables;
    }

    /// <summary>Replaces every marker in the <c>--name</c> list with the name the environment holds.</summary>
    /// <param name="args">The arguments as the previous step left them.</param>
    /// <param name="context">Gives the environment variables.</param>
    /// <returns>
    /// The arguments with the name in place of each marker; the same arguments when no <c>--name</c> holds one;
    /// or the problem when the name is wanted but no variable holds it.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ExpansionResult Expand(IReadOnlyList<string> args, ProcessContext context)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(context);

        var wanted = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Where(i => args[i] == CommandLine.NameOption && HasMarker(args[i + 1]))
            .ToArray();
        if (wanted.Length == 0)
        {
            return ExpansionResult.Of(args);
        }

        var name = variables.Select(context.Environment).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
        if (name is null)
        {
            return ExpansionResult.Failed($"{marker} needs to know {meaning}, but {string.Join(" and ", variables)} are not set.");
        }

        var expanded = args.ToList();
        foreach (var at in wanted)
        {
            expanded[at + 1] = string.Join(NameList.Separator, expanded[at + 1].Split(NameList.Separator).Select(item => IsMarker(item) ? name : item));
        }

        return ExpansionResult.Of(expanded);
    }

    /// <summary>Tells whether a name list holds the marker.</summary>
    private bool HasMarker(string list) => list.Split(NameList.Separator).Any(IsMarker);

    /// <summary>Tells whether one item of a name list is the marker.</summary>
    private bool IsMarker(string item) => string.Equals(item.Trim(), marker, StringComparison.OrdinalIgnoreCase);
}
