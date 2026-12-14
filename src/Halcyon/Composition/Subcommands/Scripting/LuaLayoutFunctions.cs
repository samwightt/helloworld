using Halcyon.Domain.Text.Framing;
using Halcyon.Domain.Text.Grids;
using Halcyon.Domain.Text.Painting;
using Halcyon.Domain.Text.Spirals;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that place text on a grid: the Lua counterparts of <c>frame</c>, <c>rotate</c>, <c>spiral</c> and <c>paint</c>.</summary>
internal static class LuaLayoutFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("frame", args => string.Join('\n', TextFrame.Draw(Text(args, 0), Choice(args, 1, FrameStyle.Single), args.Count > 2 && args[2] is not null ? Count(args, 2) : 1, args.Count > 3 ? TextOr(args, 3, "") : null))),
        new("rotate", args => string.Join('\n', TextGrid.Transform(Text(args, 0), args.Count > 1 && args[1] is not null ? Count(args, 1) : 1, Flag(args, 2), Flag(args, 3)))),
        new("paint", args => TextPainter.Paint(Text(args, 0), Choice(args, 1, PaintScheme.Rainbow), Choice(args, 2, PaintUnit.Characters))),
        new("spiral", args => string.Join('\n', TextSpiral.Wind(Text(args, 0), !Flag(args, 1), '.'))),
    ];
}
