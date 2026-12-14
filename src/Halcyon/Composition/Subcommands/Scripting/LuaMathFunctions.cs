using Halcyon.Domain.Calculation;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for number sequences: the Lua counterpart of the <c>Generators/Mathematics</c> subcommands.</summary>
internal static class LuaMathFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("sequence", args => string.Join('\n', NumberSequence.Terms(Choice(args, 0, SequenceKind.Fibonacci), CountOr(args, 1, 10), args.Count > 2 && args[2] is not null ? Count(args, 2) : 0))),
    ];
}
