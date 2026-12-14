using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>:user</c> stand for the person running the program in the value of <c>--name</c>, alone or in a list
/// (<c>--name :user,Ada</c>), taking the name from the <c>USER</c> variable, or <c>USERNAME</c> on Windows.
/// </summary>
internal sealed class CurrentUserExpander : IArgumentExpander
{
    /// <summary>What stands for the current user in a name list.</summary>
    public const string Marker = ":user";

    /// <summary>The variables that hold the current user's name, tried in order.</summary>
    private static readonly string[] Variables = ["USER", "USERNAME"];

    /// <summary>Replaces every <c>:user</c> in the <c>--name</c> list with the current user's name.</summary>
    /// <param name="args">The arguments as the previous step left them.</param>
    /// <param name="context">Gives the environment variables.</param>
    /// <returns>
    /// The arguments with the user's name in place of each marker; the same arguments when no <c>--name</c> holds one;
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

        var user = Variables.Select(context.Environment).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
        if (user is null)
        {
            return ExpansionResult.Failed($"{Marker} needs to know who you are, but {string.Join(" and ", Variables)} are not set.");
        }

        var expanded = args.ToList();
        foreach (var at in wanted)
        {
            expanded[at + 1] = string.Join(NameList.Separator, expanded[at + 1].Split(NameList.Separator).Select(item => IsMarker(item) ? user : item));
        }

        return ExpansionResult.Of(expanded);
    }

    /// <summary>Tells whether a name list holds the marker.</summary>
    private static bool HasMarker(string list) => list.Split(NameList.Separator).Any(IsMarker);

    /// <summary>Tells whether one item of a name list is the marker.</summary>
    private static bool IsMarker(string item) => string.Equals(item.Trim(), Marker, StringComparison.OrdinalIgnoreCase);
}
