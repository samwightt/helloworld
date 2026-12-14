using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands.Generators.Games;
using Halcyon.Composition.Subcommands.Generators.Simulations;
using Halcyon.Composition.Subcommands.Scripting;
using Halcyon.Composition.Subcommands.Transforms;
using Halcyon.Composition.Subcommands.Transforms.Layout;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands;

public class SubcommandCatalogTests
{
    [Fact]
    public void All_ListsEverySubcommandWithUniqueNames() =>
        Assert.Equal(["lorem", "markov", "pattern", "banner", "madlib", "wordsearch", "maze", "maze-solve", "grammar", "sudoku", "sudoku-solve", "life", "life-fate", "calendar", "dice", "odds", "mandelbrot", "acrostic", "pascal", "uuid", "cron", "calc", "lp", "bayes", "power", "abtest", "sampsize", "truth", "plot", "numeric", "ode", "bezier", "signal", "rpn", "terrain", "voronoi", "dla", "chaos", "lorenz", "logistic", "epidemic", "orbit", "flock", "pendulum", "ising", "bandit", "queue", "newton", "ant", "kuramoto", "schelling", "percolate", "walk", "heat", "morphogen", "automaton", "lsystem", "ulam", "cards", "bingo", "sandpile", "montecarlo", "nonogram", "nonogram-solve", "queens", "minesweeper", "hanoi", "lightsout", "slide", "peg", "mastermind", "magic", "nim", "tictactoe", "knight", "brainfuck", "turing", "sequence", "base", "factor", "prime", "digits", "coins", "gcd", "crt", "modpow", "rsa", "josephus", "sat", "cfrac", "aliquot", "pell", "partition", "stirling", "dyck", "gray", "zeckendorf", "checkdigit", "prng", "permute", "subset", "knapsack", "tsp", "hull", "sorting", "cipher", "cryptogram", "barcode", "barcode-read", "crack", "huffman", "stats", "table", "lines", "diff", "template", "chart", "replace", "tree", "json", "columns", "scramble", "wrap", "codec", "frame", "spiral", "rotate", "typo", "rle", "bwt", "mtf", "lzw", "hamming", "grep", "inspect", "hash", "crc", "bloom", "trie", "soundex", "tfidf", "fit", "regress", "ranktest", "kruskal", "permtest", "multitest", "normtest", "qq", "percentile", "boxcox", "interpolate", "spectrum", "filter", "entropy", "autocorrelate", "changepoint", "survival", "anova", "pairwise", "chisq", "correlate", "forecast", "trend", "ttest", "outliers", "bootstrap", "histogram", "kde", "cluster", "density", "id3", "separate", "knn", "viterbi", "pca", "chain", "classify", "freq", "paint", "anagram", "haiku", "passphrase", "digest", "bracket", "roundrobin", "markdown", "fuzzy", "simhash", "kwic", "compare", "lcs", "readability", "palindrome", "align", "spell", "ladder", "graph", "matrix", "elect", "rate", "critical", "assign", "match", "boggle", "wordle", "lua", "pipe"], SubcommandCatalog.All.Select(command => command.Name));

    [Fact]
    public void TryFind_MatchesTheExactName()
    {
        Assert.True(SubcommandCatalog.TryFind("lorem", out var command));
        Assert.Equal("lorem", command.Name);
        Assert.False(SubcommandCatalog.TryFind("LOREM", out _));
        Assert.False(SubcommandCatalog.TryFind("--name", out _));
        Assert.False(SubcommandCatalog.TryFind(null, out _));
    }

    [Fact]
    public void EveryUsage_StartsWithTheProgramAndItsName() =>
        Assert.All(SubcommandCatalog.All, command => Assert.StartsWith($"Usage: halcyon {command.Name}", command.Usage));

    [Fact]
    public void HelpLines_ListEverySubcommand()
    {
        foreach (var command in SubcommandCatalog.All)
        {
            Assert.Contains(SubcommandCatalog.HelpLines, line => line.Contains(command.Name) && line.Contains(command.Summary));
        }
    }

    [Fact]
    public void EveryGroupRegistry_HoldsOnlySubcommandsFromItsOwnNamespace()
    {
        Assert.All(GeneratorSubcommands.All, c => Assert.StartsWith("Halcyon.Composition.Subcommands.Generators.", c.GetType().Namespace));
        Assert.All(TransformSubcommands.All, c => Assert.StartsWith("Halcyon.Composition.Subcommands.Transforms.", c.GetType().Namespace));
        Assert.All(ScriptingSubcommands.All, c => Assert.Equal("Halcyon.Composition.Subcommands.Scripting", c.GetType().Namespace));
    }

    [Fact]
    public void EveryTransform_LivesInAThematicSubfolderNamespace() =>
        Assert.All(
            TransformSubcommands.All,
            c => Assert.Contains(c.GetType().Namespace!.Split('.')[^1], new[] { "Layout", "Analysis", "Encoding", "Editing" }));

    [Fact]
    public void EveryGenerator_LivesInAThematicSubfolderNamespace() =>
        Assert.All(
            GeneratorSubcommands.All,
            c => Assert.Contains(c.GetType().Namespace!.Split('.')[^1], new[] { "Prose", "Games", "Puzzles", "Simulations", "Mathematics", "NumberTheory", "Combinatorics", "Utilities" }));

    [Fact]
    public void All_IsTheGroupsInOrder() =>
        Assert.Equal(
            GeneratorSubcommands.All.Concat(TransformSubcommands.All).Concat(ScriptingSubcommands.All).Select(c => c.Name),
            SubcommandCatalog.All.Select(c => c.Name));
}
