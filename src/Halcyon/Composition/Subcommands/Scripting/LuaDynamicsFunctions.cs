using Halcyon.Domain.Calculation;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for dynamical systems, the Lua counterparts of <c>ode</c>, <c>lorenz</c>, <c>logistic</c> and <c>epidemic</c>.</summary>
internal static class LuaDynamicsFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("ode", args => Guard(() => Ode(args))),
        new("lorenz", args => Guard(() => string.Join('\n', LorenzAttractor.Integrate(10, 28, 8.0 / 3, CountOr(args, 0, 30_000), 0.01).Render(Choice(args, 1, LorenzPlane.XZ), CountOr(args, 2, 70), CountOr(args, 3, 30))))),
        new("logistic", args => Guard(() => string.Join('\n', BifurcationDiagram.Compute(RealOr(args, 0, 2.5), RealOr(args, 1, 4), CountOr(args, 2, 78), CountOr(args, 3, 28), 500, 400).Render()))),
        new("logistic_period", args => Guard(() => BifurcationDiagram.Period(Real(args, 0)))),
        new("epidemic", args => Guard(() => string.Join('\n', EpidemicModel.Run(Real(args, 0), Real(args, 1), RealOr(args, 2, 0.001), RealOr(args, 3, 0), CountOr(args, 4, 160)).Report()))),
    ];

    private static object? Ode(IReadOnlyList<object?> args)
    {
        var f = OdeSolver.FunctionOf(Text(args, 0));
        var path = OdeSolver.Solve(f, RealOr(args, 3, 0), Real(args, 1), Real(args, 2), CountOr(args, 4, 100), Choice(args, 5, OdeMethod.Rk4));
        return path[^1].Y;
    }
}
