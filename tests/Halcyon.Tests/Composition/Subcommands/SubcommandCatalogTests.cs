using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class SubcommandCatalogTests
{
    [Fact]
    public void All_ListsEverySubcommandWithUniqueNames() =>
        Assert.Equal(["lorem", "lua", "markov", "pattern", "banner", "cipher", "madlib", "stats", "table", "lines", "wordsearch", "maze", "diff", "template", "grammar", "chart", "sudoku", "replace", "life", "calendar", "dice", "tree", "pipe", "json", "mandelbrot", "acrostic", "columns", "pascal", "uuid", "scramble", "wrap", "codec", "frame", "spiral", "rotate", "typo", "rle", "cron", "grep", "inspect", "hash", "freq", "paint", "anagram", "haiku", "calc", "terrain", "automaton", "lsystem", "passphrase"], SubcommandCatalog.All.Select(command => command.Name));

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
}
