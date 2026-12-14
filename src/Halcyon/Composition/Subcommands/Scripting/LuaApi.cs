using Halcyon.Scripting.Lua;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>
/// What a Lua script can call as <c>halcyon.&lt;name&gt;</c>: the application's text generators and transforms, offered as plain functions.
/// Each refuses bad arguments with a message naming the function, which the script sees as a Lua error. The functions themselves live in
/// <see cref="LuaGeneratorFunctions" />, <see cref="LuaTransformFunctions" />, <see cref="LuaLayoutFunctions" />, <see cref="LuaEncodingFunctions" />, <see cref="LuaAnalysisFunctions" />, <see cref="LuaSearchFunctions" />, <see cref="LuaGameFunctions" />, <see cref="LuaSolverFunctions" /> <see cref="LuaStructureFunctions" />, <see cref="LuaMathFunctions" />, <see cref="LuaDynamicsFunctions" />, <see cref="LuaLatticeFunctions" />, <see cref="LuaNumberTheoryFunctions" /> and <see cref="LuaCombinatoricsFunctions" />.
/// </summary>
internal static class LuaApi
{
    /// <summary>Gets every function: the generators first, then the transforms, layouts, encodings and analyses.</summary>
    public static IReadOnlyList<LuaFunction> Functions { get; } = [.. LuaGeneratorFunctions.All, .. LuaTransformFunctions.All, .. LuaLayoutFunctions.All, .. LuaEncodingFunctions.All, .. LuaAnalysisFunctions.All, .. LuaSearchFunctions.All, .. LuaGameFunctions.All, .. LuaSolverFunctions.All, .. LuaStructureFunctions.All, .. LuaMathFunctions.All, .. LuaDynamicsFunctions.All, .. LuaLatticeFunctions.All, .. LuaNumberTheoryFunctions.All, .. LuaCombinatoricsFunctions.All];
}
