using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands.Generators.Games;
using Halcyon.Composition.Subcommands.Generators.Puzzles;
using Halcyon.Composition.Subcommands.Generators.Simulations;
using Halcyon.Composition.Subcommands.Generators.Utilities;
using Halcyon.Composition.Subcommands.Generators.Mathematics;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>The subcommands that make text from nothing (or from numbers and seeds), in the order the help lists them.</summary>
internal static class GeneratorSubcommands
{
    /// <summary>Every subcommand in this group.</summary>
    public static IReadOnlyList<ISubcommand> All { get; } =
    [
        new LoremSubcommand(),
        new MarkovSubcommand(),
        new PatternSubcommand(),
        new BannerSubcommand(),
        new MadlibSubcommand(),
        new WordsearchSubcommand(),
        new MazeSubcommand(),
        new MazeSolveSubcommand(),
        new GrammarSubcommand(),
        new SudokuSubcommand(),
        new SudokuSolveSubcommand(),
        new LifeSubcommand(),
        new LifeFateSubcommand(),
        new CalendarSubcommand(),
        new DiceSubcommand(),
        new OddsSubcommand(),
        new MandelbrotSubcommand(),
        new AcrosticSubcommand(),
        new PascalSubcommand(),
        new UuidSubcommand(),
        new CronSubcommand(),
        new CalcSubcommand(),
        new TruthSubcommand(),
        new PlotSubcommand(),
        new NumericSubcommand(),
        new RpnSubcommand(),
        new TerrainSubcommand(),
        new VoronoiSubcommand(),
        new DlaSubcommand(),
        new ChaosSubcommand(),
        new AutomatonSubcommand(),
        new LsystemSubcommand(),
        new UlamSubcommand(),
        new CardsSubcommand(),
        new BingoSubcommand(),
        new SandpileSubcommand(),
        new MontecarloSubcommand(),
        new NonogramSubcommand(),
        new NonogramSolveSubcommand(),
        new QueensSubcommand(),
        new MinesweeperSubcommand(),
        new HanoiSubcommand(),
        new LightsoutSubcommand(),
        new SlideSubcommand(),
        new PegSubcommand(),
        new MastermindSubcommand(),
        new MagicSubcommand(),
        new NimSubcommand(),
        new TictactoeSubcommand(),
        new KnightSubcommand(),
        new BrainfuckSubcommand(),
        new TuringSubcommand(),
        new SequenceSubcommand(),
        new BaseSubcommand(),
        new FactorSubcommand(),
        new PrimeSubcommand(),
        new DigitsSubcommand(),
        new CoinsSubcommand(),
        new GcdSubcommand(),
        new CrtSubcommand(),
        new ModpowSubcommand(),
        new RsaSubcommand(),
        new JosephusSubcommand(),
        new SatSubcommand(),
        new CfracSubcommand(),
        new AliquotSubcommand(),
        new PellSubcommand(),
        new PartitionSubcommand(),
        new StirlingSubcommand(),
        new DyckSubcommand(),
        new GraySubcommand(),
        new ZeckendorfSubcommand(),
        new CheckdigitSubcommand(),
        new PrngSubcommand(),
        new PermuteSubcommand(),
        new SubsetSubcommand(),
        new KnapsackSubcommand(),
        new TspSubcommand(),
        new HullSubcommand(),
        new SortingSubcommand(),
    ];
}
