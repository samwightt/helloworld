using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for grid and lattice models, the Lua counterparts of <c>ising</c>, <c>schelling</c>, <c>percolate</c>, <c>walk</c>, <c>heat</c> and <c>morphogen</c>.</summary>
internal static class LuaLatticeFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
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
        new("ant", args => Guard(() => string.Join('\n', RunAnt(args).Render(Glyphs)))),
        new("ant_colours", args => Guard(() => string.Join(",", RunAnt(args).ColourCounts()))),
        new("kuramoto", args => Guard(() => RunKuramoto(args).Order)),
        new("morphogen", args => Guard(() => string.Join('\n', RunMorphogen(args).Render()))),
        new("morphogen_coverage", args => Guard(() => RunMorphogen(args).Coverage)),
    ];

    private static HeatDiffusion RunHeat(IReadOnlyList<object?> args)
    {
        var plate = HeatDiffusion.Heat(CountOr(args, 0, 24), CountOr(args, 1, 3), Choice(args, 3, PlateEdge.Insulated), new Random(Seed(args, 4)));
        plate.Run(CountOr(args, 2, 150));
        return plate;
    }

    private const string Glyphs = " .:+*#%=oxO&";

    private static LangtonAnt RunAnt(IReadOnlyList<object?> args)
    {
        var ant = LangtonAnt.Create(TextOr(args, 0, "RL"), CountOr(args, 2, 70), CountOr(args, 3, 30));
        ant.Run(CountOr(args, 1, 11000));
        return ant;
    }

    private static KuramotoModel RunKuramoto(IReadOnlyList<object?> args)
    {
        var model = KuramotoModel.Create(CountOr(args, 3, 300), RealOr(args, 1, 1), new Random(Seed(args, 4)));
        model.Run(RealOr(args, 0, 3), RealOr(args, 2, 40));
        return model;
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
}
