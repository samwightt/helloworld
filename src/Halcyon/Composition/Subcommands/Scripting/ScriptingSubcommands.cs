namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The subcommands that run other subcommands or user scripts, in the order the help lists them.</summary>
internal static class ScriptingSubcommands
{
    /// <summary>Every subcommand in this group.</summary>
    public static IReadOnlyList<ISubcommand> All { get; } =
    [
        new LuaSubcommand(),
        new PipeSubcommand(),
    ];
}
