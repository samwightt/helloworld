namespace Halcyon.Scripting.Lua;

/// <summary>
/// A function the host offers to Lua scripts, in plain .NET terms so the host never touches the Lua library's own types.
/// Arguments arrive as <see cref="string"/>, <see cref="double"/>, <see cref="bool"/> or <see langword="null"/> (Lua's nil);
/// the result may be any of those too.
/// </summary>
/// <param name="Name">The name the script calls it by, inside the <c>halcyon</c> table (<c>halcyon.name(...)</c>).</param>
/// <param name="Body">What the function does with the script's arguments.</param>
internal sealed record LuaFunction(string Name, Func<IReadOnlyList<object?>, object?> Body);
