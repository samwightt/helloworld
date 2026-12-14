using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for continuous dynamical systems and curves, the Lua counterparts of <c>ode</c>, <c>lorenz</c>, <c>logistic</c>, <c>epidemic</c>, <c>orbit</c>, <c>flock</c>, <c>pendulum</c> and <c>bezier</c>. Grid and lattice models live in <see cref="LuaLatticeFunctions" />.</summary>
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
        new("queue_wait", args => Guard(() => RunQueue(args).MeanWait)),
        new("queue_utilisation", args => Guard(() => RunQueue(args).Utilisation)),
        new("queue_theory", args => Guard(() => QueueSimulation.TheoreticalWait(Real(args, 0), RealOr(args, 1, 1), CountOr(args, 2, 1)))),
        new("newton", args => Guard(() => string.Join('\n', RunNewton(args).Render()))),
        new("newton_shares", args => Guard(() => string.Join(",", RunNewton(args).BasinShares().Select(share => share.ToString("0.####", CultureInfo.InvariantCulture))))),
        new("bandit", args => Guard(() => string.Join('\n', Bandit(args, 1).Select(o => $"{o.Strategy} {o.Reward} {o.Regret.ToString("0.#", CultureInfo.InvariantCulture)}")))),
        new("bandit_regret", args => Guard(() => Bandit(args, 2).First(o => o.Strategy == Choose(args)).Regret)),
        new("bezier", args => Guard(() => string.Join('\n', Curve(args).Render(CountOr(args, 1, 60), CountOr(args, 2, 20))))),
        new("bezier_at", args => Guard(() => BezierAt(args))),
    ];

    private static BezierCurve Curve(IReadOnlyList<object?> args) => BezierCurve.Of(ParsedWords(args, 0, BezierCurve.ParsePoint));

    private static object? BezierAt(IReadOnlyList<object?> args)
    {
        var (x, y) = Curve(args).At(Real(args, 1));
        return string.Create(CultureInfo.InvariantCulture, $"{x:G10},{y:G10}");
    }

    private static QueueReport RunQueue(IReadOnlyList<object?> args) => QueueSimulation.Run(Real(args, 0), RealOr(args, 1, 1), CountOr(args, 2, 1), CountOr(args, 3, 5000), new Random(Seed(args, 4)));

    private static NewtonFractal RunNewton(IReadOnlyList<object?> args) => NewtonFractal.Compute(CountOr(args, 0, 3), CountOr(args, 2, 70), CountOr(args, 3, 28), RealOr(args, 1, 1), RealOr(args, 4, 0), RealOr(args, 5, 0), RealOr(args, 6, 1));

    private static IReadOnlyList<BanditOutcome> Bandit(IReadOnlyList<object?> args, int pulls) => BanditSimulation.Play(ParsedWords(args, 0, word => double.Parse(word, CultureInfo.InvariantCulture)), CountOr(args, pulls, 1000), 0.1, Seed(args, pulls + 1));

    private static string Choose(IReadOnlyList<object?> args) => TextOr(args, 1, "thompson") is var name && BanditSimulation.Strategies.Contains(name) ? name : throw new ArgumentException($"unknown strategy '{name}'. Choose one of: {string.Join(", ", BanditSimulation.Strategies)}");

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
