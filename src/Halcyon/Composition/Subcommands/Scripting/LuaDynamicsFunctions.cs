using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for dynamical systems, the Lua counterparts of <c>ode</c>, <c>lorenz</c>, <c>logistic</c>, <c>epidemic</c>, <c>orbit</c>, <c>flock</c>, <c>pendulum</c>, <c>ising</c>, <c>schelling</c>, <c>percolate</c>, <c>walk</c>, <c>heat</c> and <c>bezier</c> (the last one lives in <c>Mathematics</c> but is a curve evaluated like the rest).</summary>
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
        new("orbit", args => Guard(() => string.Join('\n', OrbitSimulation.Run(CountOr(args, 0, 4), CountOr(args, 1, 30), CountOr(args, 2, 1), new Random(Seed(args, 3))).Render(CountOr(args, 4, 80), CountOr(args, 5, 30))))),
        new("flock", args => Guard(() => Flock(args))),
        new("pendulum", args => Guard(() => Pendulum(args))),
        new("pendulum_divergence", args => Guard(() => DivergenceOf(args))),
        new("ising", args => Guard(() => string.Join('\n', RunIsing(args).Render()))),
        new("ising_magnetisation", args => Guard(() => RunIsing(args).Magnetisation)),
        new("schelling", args => Guard(() => string.Join('\n', RunSchelling(args).Render()))),
        new("schelling_segregation", args => Guard(() => RunSchelling(args).Segregation)),
        new("percolate", args => Guard(() => string.Join('\n', Percolation.Generate(CountOr(args, 0, 40), RealOr(args, 1, 0.6), new Random(Seed(args, 2))).Render()))),
        new("percolate_chance", args => Guard(() => Percolation.CrossingChance(CountOr(args, 0, 40), RealOr(args, 1, 0.6), CountOr(args, 2, 200), new Random(Seed(args, 3))))),
        new("walk", args => Guard(() => string.Join('\n', RandomWalk.Take(CountOr(args, 0, 500), Flag(args, 1), new Random(Seed(args, 2))).Render(CountOr(args, 3, 70), CountOr(args, 4, 26))))),
        new("walk_spread", args => Guard(() => RandomWalk.Spread(CountOr(args, 0, 500), CountOr(args, 1, 200), Flag(args, 2), new Random(Seed(args, 3))).RootMeanSquare)),
        new("heat", args => Guard(() => string.Join('\n', RunHeat(args).Render()))),
        new("heat_peak", args => Guard(() => RunHeat(args).Peak)),
        new("heat_total", args => Guard(() => RunHeat(args).Total)),
        new("morphogen", args => Guard(() => string.Join('\n', RunMorphogen(args).Render()))),
        new("morphogen_coverage", args => Guard(() => RunMorphogen(args).Coverage)),
        new("bezier", args => Guard(() => string.Join('\n', Curve(args).Render(CountOr(args, 1, 60), CountOr(args, 2, 20))))),
        new("bezier_at", args => Guard(() => BezierAt(args))),
    ];

    private static HeatDiffusion RunHeat(IReadOnlyList<object?> args)
    {
        var plate = HeatDiffusion.Heat(CountOr(args, 0, 24), CountOr(args, 1, 3), Choice(args, 3, PlateEdge.Insulated), new Random(Seed(args, 4)));
        plate.Run(CountOr(args, 2, 150));
        return plate;
    }

    private static ReactionDiffusion RunMorphogen(IReadOnlyList<object?> args)
    {
        var field = ReactionDiffusion.Seed(CountOr(args, 4, 64), CountOr(args, 5, 28), RealOr(args, 0, 0.0545), RealOr(args, 1, 0.062), new Random(Seed(args, 3)));
        field.Run(CountOr(args, 2, 2000));
        return field;
    }

    private static IsingModel RunIsing(IReadOnlyList<object?> args)
    {
        var model = IsingModel.Create(CountOr(args, 0, 40), Flag(args, 4), new Random(Seed(args, 3)));
        model.Run(CountOr(args, 2, 200), RealOr(args, 1, 2));
        return model;
    }

    private static SchellingModel RunSchelling(IReadOnlyList<object?> args)
    {
        var model = SchellingModel.Create(CountOr(args, 0, 30), RealOr(args, 1, 0.1), new Random(Seed(args, 4)));
        model.Run(CountOr(args, 3, 100), RealOr(args, 2, 0.4));
        return model;
    }

    private static BezierCurve Curve(IReadOnlyList<object?> args) => BezierCurve.Of(ParsedWords(args, 0, BezierCurve.ParsePoint));

    private static object? BezierAt(IReadOnlyList<object?> args)
    {
        var (x, y) = Curve(args).At(Real(args, 1));
        return string.Create(CultureInfo.InvariantCulture, $"{x:G10},{y:G10}");
    }

    private static object? Flock(IReadOnlyList<object?> args)
    {
        var flock = FlockSimulation.Scatter(CountOr(args, 0, 60), CountOr(args, 3, 70), CountOr(args, 4, 24), new Random(Seed(args, 2)));
        flock.Advance(CountOr(args, 1, 150));
        return string.Join('\n', flock.Render());
    }

    private static object? Pendulum(IReadOnlyList<object?> args)
    {
        var pendulum = DoublePendulum.Release(Real(args, 0), Real(args, 1), RealOr(args, 2, 20));
        var twin = args.Count > 3 && args[3] is not null ? DoublePendulum.Release(Real(args, 0) + Real(args, 3), Real(args, 1), RealOr(args, 2, 20)) : null;
        return string.Join('\n', pendulum.Render(70, 28, twin));
    }

    private static object? DivergenceOf(IReadOnlyList<object?> args)
    {
        var pendulum = DoublePendulum.Release(Real(args, 0), Real(args, 1), Real(args, 2));
        return pendulum.DivergenceTime(DoublePendulum.Release(Real(args, 0) + Real(args, 3), Real(args, 1), Real(args, 2)), RealOr(args, 4, 1));
    }

    private static object? Ode(IReadOnlyList<object?> args)
    {
        var f = OdeSolver.FunctionOf(Text(args, 0));
        var path = OdeSolver.Solve(f, RealOr(args, 3, 0), Real(args, 1), Real(args, 2), CountOr(args, 4, 100), Choice(args, 5, OdeMethod.Rk4));
        return path[^1].Y;
    }
}
